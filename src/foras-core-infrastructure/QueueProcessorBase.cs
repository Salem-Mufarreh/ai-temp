using System.Text.Json;
using Azure.Messaging.ServiceBus;
using foras_core_common;
using foras_core_infrastructure.Constants;
using foras_core_infrastructure.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace foras_core_infrastructure;

public abstract class QueueProcessorBase : BackgroundService
{
    private readonly ServiceBusClient _client;
    private readonly ILogger _logger;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly string _queueName;
    private ServiceBusProcessor? _processor;

    protected QueueProcessorBase(
        ServiceBusClient client,
        ILogger logger,
        IConfiguration configuration,
        IServiceScopeFactory scopeFactory,
        string configKey,
        string fallbackQueueName)
    {
        _client = client;
        _logger = logger;
        _scopeFactory = scopeFactory;
        _queueName = configuration.GetValue<string>(configKey) ?? fallbackQueueName;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _processor = _client.CreateProcessor(_queueName, new ServiceBusProcessorOptions
        {
            AutoCompleteMessages = false,
            MaxConcurrentCalls = 4,
            MaxAutoLockRenewalDuration = TimeSpan.FromMinutes(30)
        });

        _processor.ProcessMessageAsync += HandleMessageAsync;
        _processor.ProcessErrorAsync += HandleErrorAsync;

        await _processor.StartProcessingAsync(stoppingToken);
        _logger.LogInformation("Started Service Bus processor for {Queue}", _queueName);

        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            await StopAndDisposeAsync(CancellationToken.None);
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await StopAndDisposeAsync(cancellationToken);
        await base.StopAsync(cancellationToken);
    }

    private async Task StopAndDisposeAsync(CancellationToken cancellationToken)
    {
        var processor = _processor;
        if (processor is null) return;

        _processor = null;

        try
        {
            await processor.StopProcessingAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed stopping Service Bus processor for {Queue}", _queueName);
        }

        try
        {
            await processor.DisposeAsync();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed disposing Service Bus processor for {Queue}", _queueName);
        }
    }

    private async Task HandleMessageAsync(ProcessMessageEventArgs args)
    {
        try
        {
            var message = args.Message.Body.ToString();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var eventMessage = JsonSerializer.Deserialize<EventMessageBase>(message, options);

            if (eventMessage == null)
            {
                _logger.LogWarning("Unable to deserialize message body to EventMessageBase");
                await SafeDeadLetterAsync(args, "InvalidMessageFormat");
                return;
            }

            using var scope = _scopeFactory.CreateScope();
            var userContext = scope.ServiceProvider.GetRequiredService<IUserContext>();

            if (userContext is BackgroundServiceUserContext backgroundContext)
            {
                backgroundContext.SetContext(
                    eventMessage.Context?.UserId,
                    eventMessage.Context?.TenantId,
                    eventMessage.Context?.CorrelationId.ToString(),
                    eventMessage.Context?.IpAddress
                );
            }

            if (!IsTenantOptional(eventMessage.Metadata.Type))
            {
                _logger.LogError("No tenant configuration found for event type {EventType}. Abandoning message.",
                    eventMessage.Metadata?.Type);
                await SafeAbandonAsync(args);
                return;
            }

            await ProcessMessageAsync(eventMessage, message, scope, args);
            await SafeCompleteAsync(args);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing message. Will abandon: {MessageId}", args.Message.MessageId);
            await SafeAbandonAsync(args);
        }
    }

    private static bool IsTenantOptional(EventType eventType)
    {
        return eventType is
            EventType.ResumeAnalysis or
            EventType.JdGenerator or
            EventType.ResumeParser;
    }

    private Task HandleErrorAsync(ProcessErrorEventArgs args)
    {
        _logger.LogError(args.Exception, "Service Bus error. Source: {Source}", args.ErrorSource);
        return Task.CompletedTask;
    }

    private async Task SafeCompleteAsync(ProcessMessageEventArgs args)
    {
        try
        {
            await args.CompleteMessageAsync(args.Message);
        }
        catch (ServiceBusException sbEx) when (sbEx.Reason == ServiceBusFailureReason.MessageLockLost)
        {
        }
    }

    private async Task SafeAbandonAsync(ProcessMessageEventArgs args)
    {
        try
        {
            await args.AbandonMessageAsync(args.Message);
        }
        catch (ServiceBusException sbEx) when (sbEx.Reason == ServiceBusFailureReason.MessageLockLost)
        {
        }
    }

    private async Task SafeDeadLetterAsync(ProcessMessageEventArgs args, string reason, string? description = null)
    {
        try
        {
            await args.DeadLetterMessageAsync(args.Message, reason, description);
        }
        catch (ServiceBusException sbEx) when (sbEx.Reason == ServiceBusFailureReason.MessageLockLost)
        {
        }
    }

    protected abstract Task ProcessMessageAsync(
        EventMessageBase baseMessage,
        string rawJson,
        IServiceScope scope,
        ProcessMessageEventArgs args);
}
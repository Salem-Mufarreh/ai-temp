using System.Text;
using System.Text.Json;
using Azure.Messaging.ServiceBus;
using foras_core_application.Services.Interfaces.Infrastructure;
using Microsoft.Extensions.Logging;

namespace foras_core_infrastructure.Events;

public class ServiceBusService(ServiceBusClient serviceBusClient, ILogger<ServiceBusService> logger)
    : IServiceBusService
{
    private const int MaxExecutionWaitTime = 10;
    private const int MaxDeliveryCount = 10;
    private const string DeliveryCount = "DeliveryCount";
    private readonly Dictionary<string, ServiceBusSender> _serviceBusSenders = new();

    public Task SendAsync<TMessageType>(TMessageType message, string queueOrTopicName,
        DateTime? scheduledSendDateTime = null, Dictionary<string, object>? properties = null)
    {
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var json = JsonSerializer.Serialize(message, options);

        var sbMessage = new ServiceBusMessage(Encoding.UTF8.GetBytes(json))
        {
            MessageId = Guid.NewGuid().ToString()
        };
        if (properties != null)
        {
            foreach (KeyValuePair<string, object> kvps in properties)
            {
                sbMessage.ApplicationProperties.Add(kvps);
            }
        }

        if (scheduledSendDateTime.HasValue)
        {
            sbMessage.ScheduledEnqueueTime = scheduledSendDateTime.Value.ToUniversalTime();
        }

        var serviceBusSender = GetServiceBusSender(queueOrTopicName);

        return serviceBusSender.SendMessageAsync(sbMessage);
    }

    public async Task ReprocessAllDeadLettersAsync(string queueOrTopicName, int retryDeliveryCount,
        string? subscriptionName = null)
    {
        var receiver = GetServiceBusReceiver(queueOrTopicName, subscriptionName, SubQueue.DeadLetter);
        var sender = GetServiceBusSender(queueOrTopicName);

        while (true)
        {
            var message = await receiver.PeekMessageAsync();
            if (message == null)
            {
                break;
            }

            var currentDeliveryCount = message.ApplicationProperties.ContainsKey(DeliveryCount)
                ? int.Parse(message.ApplicationProperties[DeliveryCount].ToString()!)
                : message.DeliveryCount;

            if (MaxDeliveryCount + retryDeliveryCount <= currentDeliveryCount)
            {
                continue;
            }

            message = await receiver.ReceiveMessageAsync(TimeSpan.FromSeconds(MaxExecutionWaitTime));

            var queueMessage = new ServiceBusMessage(message.Body)
            {
                MessageId = Guid.NewGuid().ToString()
            };

            queueMessage.ApplicationProperties.Add(DeliveryCount, message.DeliveryCount + 1);

            await sender.SendMessageAsync(queueMessage);

            await receiver.CompleteMessageAsync(message);
        }
    }

    public async Task ResubmitDeadLettersAsync(string queueOrTopicName, string? subscriptionName = null,
        int daysBefore = 1, int retryDeliveryCount = 2)
    {
        logger.LogInformation("Resubmit dead letters - Started");

        const string deliveryCount = "DeliveryCount";

        var receiver = GetServiceBusReceiver(queueOrTopicName, subscriptionName: subscriptionName,
            subQueue: SubQueue.DeadLetter);
        var sender = GetServiceBusSender(queueOrTopicName);

        while (true)
        {
            var message = await receiver.ReceiveMessageAsync();
            if (message == null)
            {
                break;
            }

            var messageId = message.MessageId;

            logger.LogInformation("Resubmit dead letters - MessageId {messageId}", messageId);

            bool resubmitDeadLetterFlag = true;
            int currentDeliveryCount = 0;

            if (message.EnqueuedTime.Date < DateTime.UtcNow.Date.AddDays(-daysBefore))
            {
                logger.LogInformation("Resubmit dead letters - Enqueued date validation - MessageId {messageId}",
                    messageId);
                resubmitDeadLetterFlag = false;
            }
            else
            {
                currentDeliveryCount = message.ApplicationProperties.TryGetValue(deliveryCount, out var property)
                    ? int.Parse(property.ToString()!)
                    : 0;
                if (currentDeliveryCount >= retryDeliveryCount)
                {
                    logger.LogInformation("Resubmit dead letters - Delivery count validation - MessageId {messageId}",
                        messageId);
                    resubmitDeadLetterFlag = false;
                }
            }

            var messageBody = message.Body;

            try
            {
                if (resubmitDeadLetterFlag)
                {
                    var queueMessage = new ServiceBusMessage(messageBody) { MessageId = messageId };
                    queueMessage.ApplicationProperties.Add(deliveryCount, currentDeliveryCount + 1);

                    await sender.SendMessageAsync(queueMessage);
                    logger.LogInformation("Resubmit dead letters - Message sent - MessageIds {messageId}", messageId);
                }

                await receiver.CompleteMessageAsync(message); // remove dead letter message
                logger.LogInformation(
                    "Resubmit dead letters - Message completed - MessageId {messageId} : MessageBody {messageBody}",
                    messageId, messageBody.ToString());
            }
            catch (Exception ex)
            {
                logger.LogError(ex,
                    "Resubmit dead letters - Exception - MessageId {messageId}: MessageBody {messageBody}", messageId,
                    messageBody.ToString());
            }
        }

        await receiver.CloseAsync();

        logger.LogInformation("Resubmit dead letters - Completed");
    }

    private ServiceBusReceiver GetServiceBusReceiver(string queueOrTopicName, string? subscriptionName = null,
        SubQueue subQueue = SubQueue.None, ServiceBusReceiveMode serviceBusReceiveMode = ServiceBusReceiveMode.PeekLock)
    {
        var receiverOptions = new ServiceBusReceiverOptions
        {
            SubQueue = subQueue,
            ReceiveMode = serviceBusReceiveMode
        };

        return string.IsNullOrWhiteSpace(subscriptionName)
            ? serviceBusClient.CreateReceiver(queueOrTopicName, receiverOptions)
            : serviceBusClient.CreateReceiver(queueOrTopicName, subscriptionName, receiverOptions);
    }

    private ServiceBusSender GetServiceBusSender(string queueOrTopicName)
    {
        _serviceBusSenders.TryGetValue(queueOrTopicName, out ServiceBusSender? serviceBusSender);

        if (serviceBusSender == null)
        {
            serviceBusSender = serviceBusClient.CreateSender(queueOrTopicName);
            _serviceBusSenders.Add(queueOrTopicName, serviceBusSender);
        }

        return serviceBusSender;
    }
}
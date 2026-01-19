using System.Text.Json;
using Azure.Messaging.ServiceBus;
using foras_core_application.Models;
using foras_core_application.Services.Interfaces;
using foras_core_infrastructure.Constants;
using foras_core_infrastructure.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace foras_core_infrastructure;

public class ResumeQueueProcessor(
    ServiceBusClient client,
    ILogger<ResumeQueueProcessor> logger,
    IConfiguration configuration,
    IServiceScopeFactory serviceScopeFactory) : QueueProcessorBase(client, logger, configuration, serviceScopeFactory,
    SettingsConstants.ResumeAnalysisRequestQueue, ServiceBusName.ResumeAnalysisRequestQueue)
{
    protected override async Task ProcessMessageAsync(EventMessageBase baseMessage, string rawJson, IServiceScope scope,
        ProcessMessageEventArgs args)
    {
        logger.LogInformation($"Resume analysis request received: {rawJson}");

        var action = baseMessage.Metadata.Action;
        var type = baseMessage.Metadata.Type;
        var service = scope.ServiceProvider.GetRequiredService<IIngestResumeAnalysisService>();
        
        switch (type)
        {
            case EventType.JdGenerator:
                // JD generator request
                break;
            case EventType.ResumeParser:
            {
                // normal parse resume
                var eventMessage = JsonSerializer.Deserialize<EventMessage<ResumeParseRequest>>(rawJson,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                var data = eventMessage!.Data;
                await service.IngestAsync(data.Container, data.Filepath, data.CandidateId);
                break;
            }
            case EventType.ResumeAnalysis:
            {
                // resume analysis request
                var eventMessage = JsonSerializer.Deserialize<EventMessage<ResumeAnalysisRequest>>(rawJson,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                var data = eventMessage!.Data;
                await service.IngestAsync(data.Container, data.Path, data.OpportunityId, data.ApplicationId);
                break;
            }
            default:
                logger.LogWarning("Unknown event type: {Type}", type);
                break;
        }
    }
}
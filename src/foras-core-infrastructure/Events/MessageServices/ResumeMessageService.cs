using foras_core_application.Models;
using foras_core_application.Services.Interfaces.Infrastructure;
using foras_core_application.Services.Interfaces.Infrastructure.MessageServices;
using foras_core_common;
using foras_core_infrastructure.Constants;
using foras_core_infrastructure.Models;
using foras_core_infrastructure.Models.EventData;
using Microsoft.Extensions.Configuration;

namespace foras_core_infrastructure.Events.MessageServices;

internal class ResumeMessageService(
    IServiceBusService serviceBusService,
    IUserContext userContext,
    IConfiguration config) : BaseServiceBusMessageService(serviceBusService, userContext), IResumeMessageService
{
    public async Task NotifyResumeProcessedAsync(string container, string path, Guid resumeId)
    {
        var metadata = new EventMetadata(EventType.ResumeParser, EventAction.Analyzed);
        var data = new ResumeProcessEventData(container, path, resumeId);
        await SendAsync(data, metadata,
            config.GetValue<string>(SettingsConstants.ResumeAnalysisResponseQueue) ??
            ServiceBusName.ResumeAnalysisResponseQueue);
    }

    public async Task NotifyResumeAnalysisAsync(string container, string path, Guid applicationId)
    {
        var metadata = new EventMetadata(EventType.ResumeAnalysis, EventAction.Analyzed);
        var data = new ResumeAnalysisEventData(container, path, applicationId);
        await SendAsync(data, metadata,
            config.GetValue<string>(SettingsConstants.ResumeAnalysisResponseQueue) ??
            ServiceBusName.ResumeAnalysisResponseQueue);
    }

    public async Task NotifyJobDescriptionGeneratedAsync(Guid id)
    {
        throw new NotImplementedException();
    }
}
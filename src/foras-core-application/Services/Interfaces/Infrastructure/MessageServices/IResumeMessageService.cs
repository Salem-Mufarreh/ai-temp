using foras_core_application.Models;

namespace foras_core_application.Services.Interfaces.Infrastructure.MessageServices;

public interface IResumeMessageService
{
    Task NotifyResumeProcessedAsync(string container, string path, Guid resumeId);
    Task NotifyResumeAnalysisAsync(string container, string path, Guid applicationId);
    Task NotifyJobDescriptionGeneratedAsync(Guid id);
}
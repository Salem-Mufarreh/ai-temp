using foras_core_common;

namespace foras_core_application.Services.Interfaces;

public interface IResumeAnalysisOrchestrator
{
    Task<Result> AnalyzeResumeAsync(string container, string filepath, Guid opportunityId, Guid applicationId);
    Task<Result> ParseResumeAsync(string container, string filepath, Guid resumeId);
    Task<Result> GenerateJdAsync(Guid id);
}
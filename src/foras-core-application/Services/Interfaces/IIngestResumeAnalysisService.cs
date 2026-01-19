namespace foras_core_application.Services.Interfaces;

public interface IIngestResumeAnalysisService
{
    Task IngestAsync(string container, string path,Guid opportunityId, Guid applicationId);
    Task IngestAsync(string container, string path, Guid candidateId);
}
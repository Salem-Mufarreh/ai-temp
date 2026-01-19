using foras_core_application.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace foras_core_application.Services;

public class IngestResumeAnalysisService(
    IResumeAnalysisOrchestrator resumeAnalysisOrchestrator,
    ILogger<IngestResumeAnalysisService> logger) : IIngestResumeAnalysisService
{
    public async Task IngestAsync(string container, string path, Guid opportunityId, Guid applicationId)
    {
        logger.LogInformation("Ingesting resume analysis request for {Container}/{Filepath}", container, path);
        
        var result = await resumeAnalysisOrchestrator.AnalyzeResumeAsync(container, path, opportunityId, applicationId);
        
        if (result.IsFailure)
        {
            logger.LogError("Failed to analyze resume: {Error}", result.Errors);
            return;
        }
        
        logger.LogInformation("Resume analysis completed");
    }

    public async Task IngestAsync(string container, string path, Guid candidateId)
    {
        logger.LogInformation("Ingesting resume analysis request for {Container}/{Filepath}", container, path);
        
        var result = await resumeAnalysisOrchestrator.ParseResumeAsync(container, path, candidateId);
        
        if (result.IsFailure)
        {
            logger.LogError("Failed to analyze resume: {Error}", result.Errors);
            return;
        }
        
        logger.LogInformation("Resume analysis completed");
    }
}
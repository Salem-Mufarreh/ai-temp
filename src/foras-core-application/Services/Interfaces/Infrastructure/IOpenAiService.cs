using foras_core_common;

namespace foras_core_application.Services.Interfaces.Infrastructure;

public interface IOpenAiService
{
    Task<Result<string>> ParseResumeAsync(string rawResume);
    Task<Result<string>> AnalyzeResumeAsync(string rawResume,string jobDescription);
    Task GenerateJdAsync();
    Task<Result<float[]>>  GenerateEmbeddingAsync(string rawText, CancellationToken cancellationToken = default);
}
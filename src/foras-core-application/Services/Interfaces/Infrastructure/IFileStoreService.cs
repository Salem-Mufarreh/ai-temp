using foras_core_common;

namespace foras_core_application.Services.Interfaces.Infrastructure;

public interface IFileStoreService
{
    Task<Result<Tuple<Stream, string>>> GetFileAsync(string containerName, string blobRelativePath);
    Task<Result<string>> SaveAnalyzedResumeAsync(Stream fileStream, Guid applicationId);
    Task<Result<string>> SaveParsedResumeAsync(Stream fileStream, Guid resumeId);
}
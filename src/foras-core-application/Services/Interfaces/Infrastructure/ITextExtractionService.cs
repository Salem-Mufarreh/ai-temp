using foras_core_common;

namespace foras_core_application.Services.Interfaces.Infrastructure;

public interface ITextExtractionService
{
    Task<Result<string>> ExtractTextAsync(Stream stream, string contentType,
        CancellationToken cancellationToken = default);
}
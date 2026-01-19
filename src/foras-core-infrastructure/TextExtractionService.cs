using foras_core_application.Services.Interfaces.Infrastructure;
using foras_core_common;
using foras_core_infrastructure.Interfaces;
using Microsoft.Extensions.Logging;

namespace foras_core_infrastructure;

public class TextExtractionService(
    ILogger<TextExtractionService> logger,
    IEnumerable<IDocumentExtractor> extractors)
    : ITextExtractionService
{
    public async Task<Result<string>> ExtractTextAsync(Stream stream, string contentType, CancellationToken cancellationToken = default)
    {
        try
        {
            var extractor = extractors.FirstOrDefault(e => e.CanHandle(contentType));
            if (extractor == null)
            {
                logger.LogError("No extractor found for content type {ContentType}", contentType);
                return Result<string>.Fail(Error.NullValue);
            }
            
            if (stream.CanSeek)
            {
                stream.Position = 0;
            }
            
            var extractedText = await extractor.ExtractTextAsync(stream, cancellationToken);

            if (string.IsNullOrWhiteSpace(extractedText))
            {
                logger.LogWarning("Extraction completed but no text was found");
                return Result<string>.Success(string.Empty);
            }

            logger.LogInformation("Successfully extracted {CharacterCount} characters", extractedText.Length);
            return Result<string>.Success(extractedText);
        }
        catch (OperationCanceledException)
        {
            logger.LogInformation("Text extraction was cancelled");
            return Result<string>.Fail(Error.NullValue);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error during text extraction for content type {ContentType}", contentType);
            return Result<string>.Fail(Error.NullValue);
        }
    }
}
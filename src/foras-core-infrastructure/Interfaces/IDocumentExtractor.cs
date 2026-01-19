namespace foras_core_infrastructure.Interfaces;

public interface IDocumentExtractor
{
    Task<string> ExtractTextAsync(Stream stream, CancellationToken cancellationToken);
    bool CanHandle(string contentType);
}
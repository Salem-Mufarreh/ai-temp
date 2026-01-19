using System.Text;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using foras_core_infrastructure.Interfaces;
using Microsoft.Extensions.Logging;

namespace foras_core_infrastructure;

public class WordExtractor(ILogger<WordExtractor> logger) : IDocumentExtractor
{
    private static readonly string[] SupportedTypes = 
    { 
        "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        "application/msword",
        ".docx",
        ".doc"
    };    public bool CanHandle(string contentType) => 
        SupportedTypes.Any(type => contentType?.Contains(type, StringComparison.OrdinalIgnoreCase) ?? false);
    public async Task<string> ExtractTextAsync(Stream stream, CancellationToken cancellationToken)
    {
        if (stream == null || !stream.CanRead)
            throw new ArgumentException("Stream must be readable", nameof(stream));

        return await Task.Run(() =>
        {
            try
            {
                // Copy stream to memory if not seekable
                using var memoryStream = new MemoryStream();
                stream.CopyTo(memoryStream);
                memoryStream.Position = 0;

                using var wordDoc = WordprocessingDocument.Open(memoryStream, false);
                var body = wordDoc.MainDocumentPart?.Document?.Body;

                if (body == null)
                {
                    logger.LogWarning("Word document body is empty");
                    return string.Empty;
                }

                var textBuilder = new StringBuilder();

                // Extract text while preserving structure
                foreach (var element in body.Elements())
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ExtractElementText(element, textBuilder);
                }

                return textBuilder.ToString().Trim();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error extracting text from Word document");
                throw new InvalidOperationException("Failed to extract text from Word document", ex);
            }
        }, cancellationToken);
    }
    private void ExtractElementText(OpenXmlElement element, StringBuilder builder)
    {
        switch (element)
        {
            case Paragraph paragraph:
                var paragraphText = paragraph.InnerText;
                if (!string.IsNullOrWhiteSpace(paragraphText))
                {
                    builder.AppendLine(paragraphText);
                }
                break;

            case Table table:
                foreach (var row in table.Elements<TableRow>())
                {
                    var rowTexts = row.Elements<TableCell>()
                        .Select(cell => cell.InnerText.Trim())
                        .Where(text => !string.IsNullOrWhiteSpace(text));
                    
                    builder.AppendLine(string.Join(" | ", rowTexts));
                }
                builder.AppendLine();
                break;

            default:
                // Recursively process child elements
                foreach (var child in element.Elements())
                {
                    ExtractElementText(child, builder);
                }
                break;
        }
    }
}
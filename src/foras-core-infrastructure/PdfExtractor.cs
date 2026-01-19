using System.Text;
using foras_core_infrastructure.Interfaces;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Listener;
using Microsoft.Extensions.Logging;

namespace foras_core_infrastructure;

public class PdfExtractor(ILogger<PdfExtractor> logger) : IDocumentExtractor
{
    private static readonly string[] SupportedTypes = { "application/pdf" };
    
    public bool CanHandle(string contentType) => 
        SupportedTypes.Any(type => contentType?.Contains(type, StringComparison.OrdinalIgnoreCase) ?? false);
    public async Task<string> ExtractTextAsync(Stream stream, CancellationToken cancellationToken)
    {
        if (stream == null || !stream.CanRead)
            throw new ArgumentException("Stream must be readable", nameof(stream));
        return await Task.Run(() =>
        {
            try
            {
                using var pdfReader = new PdfReader(stream);
                using var pdfDoc = new PdfDocument(pdfReader);
                
                var textBuilder = new StringBuilder();
                
                var strategy = new LocationTextExtractionStrategy();

                for (int page = 1; page <= pdfDoc.GetNumberOfPages(); page++)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var pageText = PdfTextExtractor.GetTextFromPage(pdfDoc.GetPage(page), strategy);
                    
                    // Normalize the text to handle mixed RTL/LTR content properly
                    var normalizedText = NormalizeMultilingualText(pageText);
                    textBuilder.AppendLine(normalizedText);
                    
                    logger.LogDebug("Extracted text from PDF page {Page} with multilingual support", page);
                }

                var result = textBuilder.ToString().Trim();
                
                // Log if mixed-direction text is detected
                if (ContainsMixedDirections(result))
                {
                    logger.LogInformation("Document contains mixed LTR/RTL text (e.g., English and Arabic)");
                }

                return result;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error extracting text from PDF");
                throw new InvalidOperationException("Failed to extract text from PDF document", ex);
            }
        }, cancellationToken);
    }

    public bool CanHandleAsync(string contentType)
    {
        throw new NotImplementedException();
    }

    private string NormalizeMultilingualText(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return text;
        return text.Normalize(NormalizationForm.FormC);
    }
    
    private bool ContainsMixedDirections(string text)
    {
        bool hasRtl = text.Any(c => IsRightToLeft(c));
        bool hasLtr = text.Any(c => IsLeftToRight(c));
        return hasRtl && hasLtr;
    }

    private bool IsRightToLeft(char c)
    {
        // Check for Arabic, Hebrew, and other RTL scripts
        return (c >= 0x0600 && c <= 0x06FF) || // Arabic
               (c >= 0x0750 && c <= 0x077F) || // Arabic Supplement
               (c >= 0x08A0 && c <= 0x08FF) || // Arabic Extended-A
               (c >= 0xFB50 && c <= 0xFDFF) || // Arabic Presentation Forms-A
               (c >= 0xFE70 && c <= 0xFEFF) || // Arabic Presentation Forms-B
               (c >= 0x0590 && c <= 0x05FF);   // Hebrew
    }

    private bool IsLeftToRight(char c)
    {
        // Check for Latin, Cyrillic, and other LTR scripts
        return (c >= 0x0041 && c <= 0x007A) || // Basic Latin
               (c >= 0x00C0 && c <= 0x024F);   // Latin Extended
    }
}
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using foras_core_application.Models;
using foras_core_application.Services.Interfaces;
using foras_core_application.Services.Interfaces.Infrastructure;
using foras_core_application.Services.Interfaces.Infrastructure.MessageServices;
using foras_core_common;
using Microsoft.Extensions.Logging;

namespace foras_core_application.Services;

public class ResumeAnalysisOrchestrator(
    IFileStoreService fileStoreService,
    ITextExtractionService textExtractionService,
    IForasService forasService,
    IOpenAiService openAiService,
    IResumeMessageService messageService,
    ILogger<ResumeAnalysisOrchestrator> logger) : IResumeAnalysisOrchestrator
{
    public async Task<Result> AnalyzeResumeAsync(string container, string filepath, Guid opportunityId, Guid applicationId)
    {
        var fileResult = await fileStoreService.GetFileAsync(container, filepath);
        if (fileResult.IsFailure)
        {
            logger.LogError($"Failed to retrieve file from storage. {container}, filepath {filepath}");
        }


        Result<string> textResult =
            await ExtractTextAsync(fileResult.Value.Item1, filepath);

        if (textResult.IsFailure)
        {
            logger.LogError("Failed to extract text from file.");
            return Result.Fail(Error.NullValue);
        }

        string jobDescription = await forasService.GetJobDescription(opportunityId);

        Result<string> result = await openAiService.AnalyzeResumeAsync(textResult.Value, jobDescription);
        var response = JsonSerializer.Deserialize<ParsedResumeReadDto>(result.Value);

        var embeddingResult = await openAiService.GenerateEmbeddingAsync(result.Value);
        
        var pathResult = await SaveResponse(response!, textResult.Value, applicationId, embeddingResult.Value, true);
        string desiredPath = string.Join('/', pathResult.Value.Split('/').Skip(1));

        await messageService.NotifyResumeAnalysisAsync(pathResult.Value.Split('/').First(), desiredPath, applicationId);
        return Result.Success();
    }

    public async Task<Result> ParseResumeAsync(string container, string filepath, Guid resumeId)
    {
        var fileResult = await fileStoreService.GetFileAsync(container, filepath);
        if (fileResult.IsFailure)
        {
            logger.LogError($"Failed to retrieve file from storage. {container}, filepath {filepath}");
        }


        Result<string> textResult =
            await ExtractTextAsync(fileResult.Value.Item1, filepath);

        if (textResult.IsFailure)
        {
            logger.LogError("Failed to extract text from file.");
            return Result.Fail(Error.NullValue);
        }

        Result<string> result = await openAiService.ParseResumeAsync(textResult.Value);
        var response = JsonSerializer.Deserialize<ParsedResumeReadDto>(result.Value);
        
        var embeddingResult = await openAiService.GenerateEmbeddingAsync(result.Value);
        
        var pathResult = await SaveResponse(response!, textResult.Value, resumeId, embeddingResult.Value, false);
        
        string desiredPath = string.Join('/', pathResult.Value.Split('/').Skip(1));
        await messageService.NotifyResumeProcessedAsync(pathResult.Value.Split('/').First(), desiredPath,  resumeId);
        return Result.Success();
    }

    public async Task<Result> GenerateJdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    private async Task<Result<string>> ExtractTextAsync(Stream fileStream, string filepath)
    {
        var extension = Path.GetExtension(filepath).ToLower();
        var contentType = extension switch
        {
            ".pdf" => "application/pdf",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".txt" => "text/plain",
            _ => "application/octet-stream"
        };

        return await textExtractionService.ExtractTextAsync(fileStream, contentType, CancellationToken.None);
    }

    private async Task<Result<string>> SaveResponse(ParsedResumeReadDto resume, string rawResume, Guid id,
        float[] embedding,
        bool isAnalysis)
    {
        var data = new
        {
            resume = resume,
            rawResume = rawResume,
            embedding
        };

        string log = JsonSerializer.Serialize(data, new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
        var stream = new MemoryStream(Encoding.UTF8.GetBytes(log));
        if (isAnalysis)
        {
            return await fileStoreService.SaveAnalyzedResumeAsync(stream, id);
        }

        return await fileStoreService.SaveParsedResumeAsync(stream, id);
    }
}
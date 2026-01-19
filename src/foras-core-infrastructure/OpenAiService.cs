using System.ClientModel;
using System.Text.Json;
using foras_core_application.Services.Interfaces.Infrastructure;
using foras_core_common;
using foras_core_infrastructure.Constants;
using Microsoft.Extensions.Configuration;
using OpenAI;
using OpenAI.Chat;
using OpenAI.Embeddings;

namespace foras_core_infrastructure;

public class OpenAiService(IConfiguration configuration) : IOpenAiService
{
    public async Task<Result<string>> ParseResumeAsync(string rawResume)
    {
        var chatClient = GetChatClientAsync();
        var messages = new List<ChatMessage>
        {
            new SystemChatMessage(GetPrompt(OpenAiFileConstants.ResumeAnalysisPrompt)),
            new UserChatMessage($"Resume:\n{rawResume}")
        };

        var options = new ChatCompletionOptions
        {
            ResponseFormat = ChatResponseFormat.CreateJsonSchemaFormat(
                jsonSchemaFormatName: "cv_parser",
                jsonSchema: BinaryData.FromString(GetJsonSchema(OpenAiFileConstants.ResumeAnalysisSchema)),
                jsonSchemaIsStrict: true
            )
        };

        var response = await chatClient.CompleteChatAsync(messages, options);

        var jsonResponse = response.Value.Content[0].Text;

        try
        {
            using var doc = JsonDocument.Parse(jsonResponse);
            return doc.RootElement.ValueKind == JsonValueKind.Object
                ? Result<string>.Success(jsonResponse)
                : Result<string>.Fail(Error.NullValue);
        }
        catch (Exception)
        {
            return Result<string>.Fail(Error.NullValue);
        }
    }

    public async Task<Result<string>> AnalyzeResumeAsync(string rawResume, string jobDescription)
    {
        var chatClient = GetChatClientAsync();
        var messages = new List<ChatMessage>
        {
            new SystemChatMessage(GetPrompt(OpenAiFileConstants.ResumeAnalysisPrompt)),
            new UserChatMessage($"Job Description \n{jobDescription}"),
            new UserChatMessage($"Resume \n{rawResume}")
        };

        var options = new ChatCompletionOptions
        {
            ResponseFormat = ChatResponseFormat.CreateJsonSchemaFormat(
                jsonSchemaFormatName: "cv_parser",
                jsonSchema: BinaryData.FromString(GetJsonSchema(OpenAiFileConstants.ResumeAnalysisSchema)),
                jsonSchemaIsStrict: true
            )
        };

        var response = await chatClient.CompleteChatAsync(messages, options);

        var jsonResponse = response.Value.Content[0].Text;

        try
        {
            using var doc = JsonDocument.Parse(jsonResponse);
            return doc.RootElement.ValueKind == JsonValueKind.Object
                ? Result<string>.Success(jsonResponse)
                : Result<string>.Fail(Error.NullValue);
        }
        catch (Exception)
        {
            return Result<string>.Fail(Error.NullValue);
        }

    }

    public async Task GenerateJdAsync()
    {
        throw new NotImplementedException();
    }
    
    public async Task<Result<float[]>> GenerateEmbeddingAsync(string text, CancellationToken cancellationToken)
    {
        var client = GetEmbeddingClientAsync();
        ClientResult<OpenAIEmbedding>? result = await client.GenerateEmbeddingAsync(text, cancellationToken: cancellationToken);
        return Result<float[]>.Success(result.Value.ToFloats().ToArray());
    }

    private ChatClient GetChatClientAsync()
    {
        var clientOptions = new OpenAIClientOptions
        {
            NetworkTimeout = TimeSpan.FromSeconds(300)
        };
        var client = new OpenAIClient(
            new ApiKeyCredential(configuration.GetValue<string>(SettingsConstants.OpenAiApiKey)!),
            clientOptions);

        return client.GetChatClient("gpt-5-nano");
    }

    private EmbeddingClient GetEmbeddingClientAsync()
    {
        var clientOptions = new OpenAIClientOptions
        {
            NetworkTimeout = TimeSpan.FromSeconds(300)
        };
        var client = new OpenAIClient(
            new ApiKeyCredential(configuration.GetValue<string>(SettingsConstants.OpenAiApiKey)!),
            clientOptions);

        return client.GetEmbeddingClient("text-embedding-3-small");
    }

    private string GetPrompt(string promptName)
    {
        string filePath = Path.Combine(AppContext.BaseDirectory, "Models/OpenAi", promptName);
        return File.ReadAllText(filePath);
    }

    private string GetJsonSchema(string jsonSchemaName)
    {
        string filePath = Path.Combine(AppContext.BaseDirectory, "Models/OpenAi", jsonSchemaName);
        return File.ReadAllText(filePath);
    }
}
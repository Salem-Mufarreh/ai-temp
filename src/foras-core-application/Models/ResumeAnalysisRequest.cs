using System.Text.Json.Serialization;

namespace foras_core_application.Models;

public class ResumeAnalysisRequest
{
    [JsonPropertyName("container")]
    public string Container { get; set; } = null!;
    [JsonPropertyName("path")]
    public string Path { get; set; } = null!;
    [JsonPropertyName("opportunityId")]
    public Guid OpportunityId { get; set; }
    [JsonPropertyName("applicationId")]
    public Guid ApplicationId { get; set; }
}
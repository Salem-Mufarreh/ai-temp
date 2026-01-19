using System.Text.Json.Serialization;

namespace foras_core_application.Models;

public class ResumeParseRequest
{
    [JsonPropertyName("container")]
    public string Container { get; set; } = null!;
    [JsonPropertyName("filepath")]
    public string Filepath { get; set; } = null!;
    [JsonPropertyName("candidateId")]
    public Guid CandidateId { get; set; }
}
namespace foras_core_infrastructure.Models.EventData;

public class ResumeAnalysisEventData
{
    public ResumeAnalysisEventData(string container, string path, Guid applicationId)
    {
        Container = container;
        Path = path;
        ApplicationId = applicationId;
    }

    public string Container { get; init; }

    public string Path { get; init; }
    public Guid ApplicationId { get; init; }
}
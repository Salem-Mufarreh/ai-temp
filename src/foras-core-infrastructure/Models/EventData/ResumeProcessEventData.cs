namespace foras_core_infrastructure.Models.EventData;

public class ResumeProcessEventData
{
    public ResumeProcessEventData(string container, string path, Guid resumeId)
    {
        Container = container;
        Path = path;
        ResumeId = resumeId;
    }

    public string Container { get; init; }

    public string Path { get; init; }
    public Guid ResumeId { get; init; }
}
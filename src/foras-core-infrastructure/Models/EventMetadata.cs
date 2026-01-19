using foras_core_infrastructure.Constants;

namespace foras_core_infrastructure.Models;

public sealed record EventMetadata
{
    public EventMetadata(EventType type, EventAction action)
    {
        Type = type;
        Action = action;
    }
    public EventMetadata() { }
    public EventType Type { get; init; }
    public EventAction Action { get; init; }
    public DateTime UtcTimestamp { get; init; } = DateTime.UtcNow;
}
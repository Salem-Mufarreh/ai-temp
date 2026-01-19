namespace foras_core_infrastructure.Models;

public record EventMessageBase
{
    public EventMessageBase(EventContext eventContext, EventMetadata metadata)
    {
        Context = eventContext;
        Metadata = metadata;
    }

    public EventMessageBase()
    {
    }

    public EventContext Context { get; init; } = default!;
    public EventMetadata Metadata { get; init; } = default!;
}

public sealed record EventMessage<T> : EventMessageBase
{
    public EventMessage(EventContext eventContext, EventMetadata metadata, T data)
    {
        Context = eventContext;
        Metadata = metadata;
        Data = data;
    }

    public EventMessage()
    {
    }

    public T Data { get; init; } = default!;
}
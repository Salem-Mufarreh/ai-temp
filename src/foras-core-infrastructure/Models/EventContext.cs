namespace foras_core_infrastructure.Models;

public sealed record EventContext
{
    public Guid? UserId { get; init; }
    public Guid? TenantId { get; init; }
    public string CorrelationId { get; init; } = Guid.NewGuid().ToString();
    public string IpAddress { get; init; } = string.Empty;
    public EventContext() { }

    public EventContext(Guid? userId, Guid? tenantId, string correlationId, string ipAddress)
    {
        UserId = userId;
        TenantId = tenantId;
        CorrelationId = correlationId;
        IpAddress = ipAddress ?? string.Empty;
    }
}
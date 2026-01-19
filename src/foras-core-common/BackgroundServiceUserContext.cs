namespace foras_core_common;

public class BackgroundServiceUserContext : IUserContext
{
    private Guid? _userId;
    private Guid? _tenantId;
    private string? _correlationId;
    private string? _ipAddress;
    
    public Guid? UserId => _userId;
    public Guid? TenantId => _tenantId;
    public string CorrelationId => _correlationId ?? string.Empty;
    public string IpAddress => _ipAddress ?? string.Empty;
    
    public void SetContext(Guid? userId, Guid? tenantId, string? correlationId, string? ipAddress)
    {
        _userId = userId;
        _tenantId = tenantId;
        _correlationId = correlationId;
        _ipAddress = ipAddress;
    }
}
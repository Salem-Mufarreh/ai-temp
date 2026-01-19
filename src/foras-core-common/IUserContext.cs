namespace foras_core_common;

public interface IUserContext
{
    Guid? UserId { get; }
    Guid? TenantId { get; }
    string CorrelationId { get; }
    string IpAddress { get; }
}
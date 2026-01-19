namespace foras_core_application.Services.Interfaces.Infrastructure;

public interface IForasService
{
    Task<string> GetJobDescription(Guid id);
}
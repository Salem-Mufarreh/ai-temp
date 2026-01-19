using foras_core_application.Services;
using foras_core_application.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace foras_core_application;

public static class DependencyInjection
{
    public static void AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddTransient<IIngestResumeAnalysisService, IngestResumeAnalysisService>();
        services.AddTransient<IResumeAnalysisOrchestrator, ResumeAnalysisOrchestrator>();
    }
}
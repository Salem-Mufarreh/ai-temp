using foras_core_application.Services.Interfaces.Infrastructure;
using foras_core_application.Services.Interfaces.Infrastructure.MessageServices;
using foras_core_infrastructure.Constants;
using foras_core_infrastructure.Events;
using foras_core_infrastructure.Events.MessageServices;
using foras_core_infrastructure.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace foras_core_infrastructure;

public static class DependencyInjection
{
    public static void AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddTransient<IFileStoreService, FileStoreService>();
        services.AddTransient<ICloudHelper, CloudHelper>();
        services.AddSingleton<IDocumentExtractor, PdfExtractor>();
        services.AddSingleton<IDocumentExtractor, WordExtractor>();
        services.AddSingleton<ITextExtractionService, TextExtractionService>();

        services.AddTransient<IOpenAiService, OpenAiService>();

        services.AddSingleton<IServiceBusService, ServiceBusService>();

        AddHostedServices(services, configuration);
        AddHttpClientServices(services, configuration);
        AddServiceBusMessageServices(services);
    }

    private static void AddHostedServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHostedService<ResumeQueueProcessor>();
    }


    private static void AddHttpClientServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient<IForasService, ForasService>("foras-services",
            client =>
            {
                client.BaseAddress = new Uri(configuration.GetValue<string>(SettingsConstants.ForasApiUrl)!);
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            });
    }

    private static void AddServiceBusMessageServices(this IServiceCollection services)
    {
        services.AddTransient<IResumeMessageService, ResumeMessageService>();
    }
}
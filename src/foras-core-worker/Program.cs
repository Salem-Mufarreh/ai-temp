using foras_core_worker;
using System.Reflection;
using Azure.Messaging.ServiceBus;
using foras_core_application;
using foras_core_infrastructure;
using Mapster;
using Serilog;
using Serilog.Formatting.Compact;

var builder = Host.CreateApplicationBuilder(args);
var services = builder.Services;
var isDevelopment = builder.Environment.IsDevelopment();

SetupConfiguration();
SetupServices();
LogServices();
AddMappings();
AddServices();

var host = builder.Build();


host.Run();
void SetupConfiguration()
{
    if (isDevelopment)
    {
        EnvironmentHelper.LoadEnvironmentVariables("../../.env");
    }

    builder.Configuration.AddEnvironmentVariables();
}

void LogServices()
{
    builder.Services.AddSerilog((services, lc) => lc
        .ReadFrom.Configuration(builder.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .WriteTo.Console(builder.Environment.IsDevelopment()
            ? new RenderedCompactJsonFormatter()
            : new CompactJsonFormatter()), writeToProviders: true);
}

void SetupServices()
{
    builder.Services.AddSingleton<ServiceBusClient>(sp =>
    {
        var configuration = sp.GetRequiredService<IConfiguration>();
        var connectionString = configuration.GetValue<string>(SettingsConstants.ServiceBusConnectionStringKey);
        return new ServiceBusClient(connectionString);
    });
}

void AddMappings()
{
    var assemblies = new List<Assembly>();
    //AddMapping(assemblies, typeof(ApiMappings));
    //AddMapping(assemblies, typeof(ApplicationMappings));
    //AddMapping(assemblies, typeof(EltonDbMappings));
    TypeAdapterConfig.GlobalSettings.Scan(assemblies.ToArray());
}

void AddMapping(List<Assembly> assemblies, Type type)
{
    var mapping = Assembly.GetAssembly(type);

    if (mapping != null)
    {
        assemblies.Add(mapping);
    }
}

void AddServices()
{
    services.AddWorkerServices();
    var configuration = builder.Configuration;
    services.AddApplicationServices(configuration);
    //services.AddAuthenticationDependencies(configuration);
    services.AddInfrastructureServices(configuration);
    //services.AddPersistenceServices(configuration);
}

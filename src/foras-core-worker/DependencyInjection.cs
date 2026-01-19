using foras_core_common;

namespace foras_core_worker;

public static class DependencyInjection
{
    public static void AddWorkerServices(this IServiceCollection services)
    {
        //services.AddHostedService<Worker>();
        services.AddScoped<BackgroundServiceUserContext>();
        services.AddScoped<IUserContext>(provider =>
        {
            return provider.GetRequiredService<BackgroundServiceUserContext>();
        });
    }
}
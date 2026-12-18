using Microsoft.Extensions.DependencyInjection;

namespace LifetimesDemo;

public static class CafeteriaExtensions
{
    public static IServiceCollection AddCafeteria(this IServiceCollection services)
    {
        services.AddTransient<CopoDescartavel>();
        services.AddScoped<Garcom>();
        services.AddSingleton<MaquinaDeEspresso>();
        return services;
    }
}

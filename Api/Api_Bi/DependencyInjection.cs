using Api_Bi.Interfaces;
using Api_Bi.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Api_Bi.Shared;

public static class DependencyInjection
{
    public static IServiceCollection AddApiBi(this IServiceCollection services)
    {
        services.AddScoped<IMovimientoService, MovimientoService>();
        return services;
    }
}

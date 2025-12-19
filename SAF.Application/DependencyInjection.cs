using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SAF.Application.STB;


using System.Reflection;

using Mapster;

namespace SAF.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        TypeAdapterConfig.GlobalSettings.Scan(Assembly.GetExecutingAssembly());
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        services.AddScoped<CatalogoService>();
        services.AddScoped<ParametroService>();
        services.AddScoped<UbicacionGeograficaService>();
        services.AddScoped<EstructuraOrganizativaService>();

        return services;
    }
}

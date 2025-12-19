using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SAF.Domain.Common;
using SAF.Domain.STB;
using SAF.Infrastructure.Context;
using SAF.Infrastructure.Repositories;

namespace SAF.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<SAFDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("SAFConnection")));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICatalogoRepository, CatalogoRepository>();
        services.AddScoped<IParametroRepository, ParametroRepository>();
        services.AddScoped<IUbicacionGeograficaRepository, UbicacionGeograficaRepository>();
        services.AddScoped<IEstructuraOrganizativaRepository, EstructuraOrganizativaRepository>();

        return services;
    }
}

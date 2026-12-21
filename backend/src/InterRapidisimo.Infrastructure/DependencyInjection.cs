using InterRapidisimo.Application.Puertos;
using InterRapidisimo.Infrastructure.Persistencia;
using InterRapidisimo.Infrastructure.Persistencia.Repositorios;
using InterRapidisimo.Infrastructure.Semilla;
using InterRapidisimo.Infrastructure.Seguridad;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace InterRapidisimo.Infrastructure;

public static class DependencyInjection
{
    public const string NombreCadenaConexion = "InterRapidisimoDb";

    /// <summary>Registra los adaptadores de salida (persistencia y seguridad).</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var cadena = configuration.GetConnectionString(NombreCadenaConexion)
                     ?? throw new InvalidOperationException($"Falta la cadena de conexión '{NombreCadenaConexion}'.");

        services.TryAddSingleton(TimeProvider.System);

        // Scoped: un DbContext por petición HTTP.
        services.AddDbContext<InterRapidisimoDbContext>(o => o.UseSqlServer(cadena));

        services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
        services.AddScoped<IParametrosTarifaRepositorio, ParametrosTarifaRepositorio>();
        services.AddScoped<ICatalogoRepositorio, CatalogoRepositorio>();
        services.AddScoped<IEnvioRepositorio, EnvioRepositorio>();
        services.AddScoped<InicializadorBaseDatos>();

        // Singleton: sin estado y seguros para concurrencia.
        services.AddSingleton<IHashContrasena, HashContrasenaPbkdf2>();
        services.AddSingleton<IGeneradorToken, GeneradorTokenJwt>();

        services.AddOptions<OpcionesJwt>()
            .Bind(configuration.GetSection(OpcionesJwt.Seccion))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<OpcionesSemilla>()
            .Bind(configuration.GetSection(OpcionesSemilla.Seccion));

        return services;
    }
}

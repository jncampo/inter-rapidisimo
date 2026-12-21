using InterRapidisimo.Application.Autenticacion;
using InterRapidisimo.Application.Catalogos;
using InterRapidisimo.Application.Envios;
using InterRapidisimo.Application.Tarifas;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace InterRapidisimo.Application;

public static class DependencyInjection
{
    /// <summary>Registra los casos de uso (puertos de entrada). Scoped: dependen de repositorios por petición.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);

        services.AddScoped<IAutenticarUsuario, AutenticarUsuario>();
        services.AddScoped<IRegistrarEnvio, RegistrarEnvio>();
        services.AddScoped<IConsultarEnvios, ConsultarEnvios>();
        services.AddScoped<IObtenerConfiguracionTarifa, ObtenerConfiguracionTarifa>();
        services.AddScoped<IConsultarCatalogos, ConsultarCatalogos>();

        return services;
    }
}

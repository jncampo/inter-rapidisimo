using InterRapidisimo.Application.Catalogos;
using InterRapidisimo.Application.Envios;
using InterRapidisimo.Domain.Envios;
using InterRapidisimo.Domain.Tarifas;

namespace InterRapidisimo.Application.Puertos;

// Puertos de salida (driven ports). Los implementan los adaptadores de Infraestructura.
// La capa de Aplicación solo conoce estas interfaces: no sabe si detrás hay EF Core, Dapper o un servicio externo.

public sealed record UsuarioCredenciales(int Id, string NombreUsuario, string NombreCompleto, string Rol, string PasswordHash, bool Activo);

public interface IUsuarioRepositorio
{
    Task<UsuarioCredenciales?> ObtenerPorNombreUsuarioAsync(string nombreUsuario, CancellationToken ct);
}

public interface IParametrosTarifaRepositorio
{
    /// <summary>Lee los parámetros vigentes directamente de BD (sin caché) para reflejar cambios en caliente.</summary>
    Task<ParametrosTarifa> ObtenerVigentesAsync(CancellationToken ct);
}

public interface ICatalogoRepositorio
{
    Task<IReadOnlyList<CiudadDto>> ListarCiudadesAsync(CancellationToken ct);
    Task<IReadOnlyList<TipoDocumentoDto>> ListarTiposDocumentoAsync(CancellationToken ct);
    Task<bool> ExisteCiudadAsync(string codigoDane, CancellationToken ct);
}

public interface IEnvioRepositorio
{
    /// <summary>Persiste el envío y devuelve el número de remesa asignado por la secuencia de BD.</summary>
    Task<long> RegistrarAsync(Envio envio, CancellationToken ct);
    Task<EnvioDetalleDto?> ObtenerDetalleAsync(long numeroRemesa, CancellationToken ct);
    Task<IReadOnlyList<EnvioDetalleDto>> ListarAsync(CancellationToken ct);
}

public interface IHashContrasena
{
    string Generar(string contrasena);
    bool Verificar(string contrasena, string hash);
}

public sealed record TokenGenerado(string Token, DateTime ExpiraUtc);

public interface IGeneradorToken
{
    TokenGenerado Generar(UsuarioCredenciales usuario);
}

/// <summary>Usuario autenticado de la petición actual (lo resuelve el adaptador HTTP a partir del JWT).</summary>
public interface IUsuarioActual
{
    int Id { get; }
}

using System.Linq.Expressions;
using InterRapidisimo.Application.Puertos;
using InterRapidisimo.Infrastructure.Persistencia;
using InterRapidisimo.Infrastructure.Persistencia.Registros;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace InterRapidisimo.Infrastructure.Semilla;

/// <summary>
/// Data Seeding idempotente de SOLO INSERCIÓN: valida la existencia por clave y agrega lo que falte.
/// Nunca actualiza ni restaura un valor existente, así los cambios hechos directamente en BD
/// (por ejemplo, el IVA o la tarifa base) sobreviven a cada reinicio.
/// </summary>
internal sealed class InicializadorBaseDatos(
    InterRapidisimoDbContext db,
    IHashContrasena hash,
    IOptions<OpcionesSemilla> opcionesSemilla,
    TimeProvider reloj,
    ILogger<InicializadorBaseDatos> logger)
{
    public async Task EjecutarAsync(CancellationToken ct = default)
    {
        if (!await db.Database.CanConnectAsync(ct))
            throw new InvalidOperationException(
                "No fue posible conectarse a la base de datos. Publique primero el proyecto 'database' (ver README).");

        var ahora = reloj.GetUtcNow().UtcDateTime;
        var insertados = 0;

        insertados += await InsertarFaltantesAsync(db.TiposDocumento, DatosSemilla.TiposDocumento, t => t.Codigo, ct);
        insertados += await InsertarFaltantesAsync(db.Ciudades, DatosSemilla.Ciudades, c => c.CodigoDane, ct);
        insertados += await InsertarFaltantesAsync(db.Parametros,
            DatosSemilla.Parametros.Select(p => new ParametroNegocioRegistro
            {
                Codigo = p.Codigo, Valor = p.Valor, Descripcion = p.Descripcion, FechaActualizacion = ahora
            }), p => p.Codigo, ct);
        insertados += await InsertarFaltantesAsync(db.RangosValorDeclarado,
            DatosSemilla.Rangos.Select(r => new RangoValorDeclaradoRegistro
            {
                Codigo = r.Codigo, ValorDesde = r.ValorDesde, ValorHasta = r.ValorHasta, Porcentaje = r.Porcentaje, Orden = r.Orden
            }), r => r.Codigo, ct);
        insertados += await InsertarUsuarioPruebaAsync(ahora, ct);

        await db.SaveChangesAsync(ct);
        logger.LogInformation("Data Seeding completado: {Insertados} registros nuevos (los existentes no se modifican).", insertados);
    }

    private async Task<int> InsertarUsuarioPruebaAsync(DateTime ahora, CancellationToken ct)
    {
        var o = opcionesSemilla.Value;
        if (await db.Usuarios.AnyAsync(u => u.NombreUsuario == o.NombreUsuario, ct))
            return 0;

        db.Usuarios.Add(new UsuarioRegistro
        {
            NombreUsuario = o.NombreUsuario,
            PasswordHash = hash.Generar(o.Contrasena), // nunca se guarda la contraseña en claro
            NombreCompleto = o.NombreCompleto,
            Rol = o.Rol,
            Activo = true,
            FechaCreacion = ahora
        });
        return 1;
    }

    private static async Task<int> InsertarFaltantesAsync<T>(
        DbSet<T> tabla, IEnumerable<T> semilla, Expression<Func<T, string>> clave, CancellationToken ct)
        where T : class
    {
        var existentes = (await tabla.Select(clave).ToListAsync(ct)).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var obtenerClave = clave.Compile();
        var faltantes = semilla.Where(s => !existentes.Contains(obtenerClave(s))).ToList();

        tabla.AddRange(faltantes);
        return faltantes.Count;
    }
}

public static class InicializadorBaseDatosExtensions
{
    /// <summary>Ejecuta el Data Seeding al arrancar la API.</summary>
    public static async Task InicializarBaseDatosAsync(this IServiceProvider servicios, CancellationToken ct = default)
    {
        await using var scope = servicios.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<InicializadorBaseDatos>().EjecutarAsync(ct);
    }
}

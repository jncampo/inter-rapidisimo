using InterRapidisimo.Application.Catalogos;
using InterRapidisimo.Application.Puertos;
using Microsoft.EntityFrameworkCore;

namespace InterRapidisimo.Infrastructure.Persistencia.Repositorios;

internal sealed class CatalogoRepositorio(InterRapidisimoDbContext db) : ICatalogoRepositorio
{
    public async Task<IReadOnlyList<CiudadDto>> ListarCiudadesAsync(CancellationToken ct) =>
        await db.Ciudades.AsNoTracking()
            .Where(c => c.Activa)
            .OrderBy(c => c.Nombre)
            .Select(c => new CiudadDto(c.CodigoDane, c.Nombre, c.Departamento))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<TipoDocumentoDto>> ListarTiposDocumentoAsync(CancellationToken ct) =>
        await db.TiposDocumento.AsNoTracking()
            .OrderBy(t => t.Codigo)
            .Select(t => new TipoDocumentoDto(t.Codigo, t.Nombre))
            .ToListAsync(ct);

    public Task<bool> ExisteCiudadAsync(string codigoDane, CancellationToken ct) =>
        db.Ciudades.AnyAsync(c => c.CodigoDane == codigoDane && c.Activa, ct);
}

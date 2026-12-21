using InterRapidisimo.Application.Puertos;

namespace InterRapidisimo.Application.Catalogos;

public sealed record CiudadDto(string CodigoDane, string Nombre, string Departamento);

public sealed record TipoDocumentoDto(string Codigo, string Nombre);

public interface IConsultarCatalogos
{
    Task<IReadOnlyList<CiudadDto>> CiudadesAsync(CancellationToken ct);
    Task<IReadOnlyList<TipoDocumentoDto>> TiposDocumentoAsync(CancellationToken ct);
}

internal sealed class ConsultarCatalogos(ICatalogoRepositorio catalogo) : IConsultarCatalogos
{
    public Task<IReadOnlyList<CiudadDto>> CiudadesAsync(CancellationToken ct) => catalogo.ListarCiudadesAsync(ct);
    public Task<IReadOnlyList<TipoDocumentoDto>> TiposDocumentoAsync(CancellationToken ct) => catalogo.ListarTiposDocumentoAsync(ct);
}

using InterRapidisimo.Application.Puertos;
using InterRapidisimo.Domain.Comun;

namespace InterRapidisimo.Application.Envios;

/// <summary>Puerto de entrada (caso de uso) HU-04/HU-05: consulta y reporte de ventas.</summary>
public interface IConsultarEnvios
{
    Task<IReadOnlyList<EnvioDetalleDto>> ListarAsync(CancellationToken ct);
    Task<EnvioDetalleDto> ObtenerAsync(long numeroRemesa, CancellationToken ct);
}

internal sealed class ConsultarEnvios(IEnvioRepositorio envios) : IConsultarEnvios
{
    public Task<IReadOnlyList<EnvioDetalleDto>> ListarAsync(CancellationToken ct) => envios.ListarAsync(ct);

    public async Task<EnvioDetalleDto> ObtenerAsync(long numeroRemesa, CancellationToken ct) =>
        await envios.ObtenerDetalleAsync(numeroRemesa, ct)
        ?? throw new RecursoNoEncontradoException($"No existe la remesa {numeroRemesa}.");
}

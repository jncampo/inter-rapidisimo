using InterRapidisimo.Application.Puertos;

namespace InterRapidisimo.Application.Tarifas;

public sealed record RangoRecargoDto(string Codigo, decimal ValorDesde, decimal ValorHasta, decimal Porcentaje);

/// <summary>Parámetros que el frontend usa para el pre-cálculo reactivo (el backend vuelve a calcular al guardar).</summary>
public sealed record ConfiguracionTarifaDto(
    decimal TarifaBase,
    decimal PesoBaseKg,
    decimal ValorKgAdicional,
    decimal TopeValorDeclarado,
    decimal VolumenMaximoM3,
    decimal PorcentajeIva,
    IReadOnlyList<RangoRecargoDto> Rangos);

public interface IObtenerConfiguracionTarifa
{
    Task<ConfiguracionTarifaDto> EjecutarAsync(CancellationToken ct);
}

internal sealed class ObtenerConfiguracionTarifa(IParametrosTarifaRepositorio parametros) : IObtenerConfiguracionTarifa
{
    public async Task<ConfiguracionTarifaDto> EjecutarAsync(CancellationToken ct)
    {
        var p = await parametros.ObtenerVigentesAsync(ct);
        return new ConfiguracionTarifaDto(
            p.TarifaBase, p.PesoBaseKg, p.ValorKgAdicional, p.TopeValorDeclarado, p.VolumenMaximoM3, p.PorcentajeIva,
            p.Rangos.Select(r => new RangoRecargoDto(r.Codigo, r.ValorDesde, r.ValorHasta, r.Porcentaje)).ToList());
    }
}

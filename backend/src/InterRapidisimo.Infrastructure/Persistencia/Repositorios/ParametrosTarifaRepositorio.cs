using InterRapidisimo.Application.Puertos;
using InterRapidisimo.Domain.Comun;
using InterRapidisimo.Domain.Tarifas;
using Microsoft.EntityFrameworkCore;

namespace InterRapidisimo.Infrastructure.Persistencia.Repositorios;

/// <summary>Adaptador de salida: arma la política tarifaria a partir de las tablas de parámetros.</summary>
internal sealed class ParametrosTarifaRepositorio(InterRapidisimoDbContext db) : IParametrosTarifaRepositorio
{
    public async Task<ParametrosTarifa> ObtenerVigentesAsync(CancellationToken ct)
    {
        var valores = await db.Parametros.AsNoTracking().ToDictionaryAsync(p => p.Codigo, p => p.Valor, ct);

        var rangos = await db.RangosValorDeclarado.AsNoTracking()
            .OrderBy(r => r.Orden)
            .Select(r => new RangoRecargo(r.Codigo, r.ValorDesde, r.ValorHasta, r.Porcentaje))
            .ToListAsync(ct);

        return ParametrosTarifa.Crear(
            tarifaBase: Leer(valores, CodigosParametro.TarifaBase),
            pesoBaseKg: Leer(valores, CodigosParametro.PesoBaseKg),
            valorKgAdicional: Leer(valores, CodigosParametro.ValorKgAdicional),
            topeValorDeclarado: Leer(valores, CodigosParametro.TopeValorDeclarado),
            volumenMaximoM3: Leer(valores, CodigosParametro.VolumenMaximoM3),
            porcentajeIva: Leer(valores, CodigosParametro.PorcentajeIva),
            rangos: rangos);
    }

    private static decimal Leer(IReadOnlyDictionary<string, decimal> valores, string codigo) =>
        valores.TryGetValue(codigo, out var valor)
            ? valor
            : throw new ConfiguracionInvalidaException($"Falta el parámetro de negocio '{codigo}' en la base de datos.");
}

/// <summary>Claves de la tabla ParametroNegocio.</summary>
public static class CodigosParametro
{
    public const string TarifaBase = "TARIFA_BASE";
    public const string PesoBaseKg = "PESO_BASE_KG";
    public const string ValorKgAdicional = "VALOR_KG_ADICIONAL";
    public const string TopeValorDeclarado = "TOPE_VALOR_DECLARADO";
    public const string VolumenMaximoM3 = "VOLUMEN_MAXIMO_M3";
    public const string PorcentajeIva = "PORCENTAJE_IVA";
}

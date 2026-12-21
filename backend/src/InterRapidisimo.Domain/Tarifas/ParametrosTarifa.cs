using InterRapidisimo.Domain.Comun;

namespace InterRapidisimo.Domain.Tarifas;

/// <summary>
/// Política tarifaria vigente. Se carga desde la base de datos en cada operación (puerto de salida),
/// por eso un cambio directo en BD se refleja de inmediato sin recompilar.
/// </summary>
public sealed record ParametrosTarifa
{
    private ParametrosTarifa() { }

    public decimal TarifaBase { get; private init; }
    public decimal PesoBaseKg { get; private init; }
    public decimal ValorKgAdicional { get; private init; }
    public decimal TopeValorDeclarado { get; private init; }
    public decimal VolumenMaximoM3 { get; private init; }
    public decimal PorcentajeIva { get; private init; }
    public IReadOnlyList<RangoRecargo> Rangos { get; private init; } = [];

    public static ParametrosTarifa Crear(
        decimal tarifaBase,
        decimal pesoBaseKg,
        decimal valorKgAdicional,
        decimal topeValorDeclarado,
        decimal volumenMaximoM3,
        decimal porcentajeIva,
        IEnumerable<RangoRecargo> rangos)
    {
        if (tarifaBase <= 0) throw new ConfiguracionInvalidaException("La tarifa base debe ser mayor que 0.");
        if (pesoBaseKg <= 0) throw new ConfiguracionInvalidaException("El peso base debe ser mayor que 0.");
        if (valorKgAdicional < 0) throw new ConfiguracionInvalidaException("El valor por kg adicional no puede ser negativo.");
        if (topeValorDeclarado <= 0) throw new ConfiguracionInvalidaException("El tope de valor declarado debe ser mayor que 0.");
        if (volumenMaximoM3 <= 0) throw new ConfiguracionInvalidaException("El límite volumétrico debe ser mayor que 0.");
        if (porcentajeIva is < 0 or > 100) throw new ConfiguracionInvalidaException("El porcentaje de IVA debe estar entre 0 y 100.");

        var lista = rangos.OrderBy(r => r.ValorDesde).ToList();
        if (lista.Count == 0) throw new ConfiguracionInvalidaException("No hay rangos de recargo por valor declarado configurados.");

        for (var i = 1; i < lista.Count; i++)
        {
            if (lista[i].ValorDesde < lista[i - 1].ValorHasta)
                throw new ConfiguracionInvalidaException($"Los rangos {lista[i - 1].Codigo} y {lista[i].Codigo} se superponen.");
        }

        return new ParametrosTarifa
        {
            TarifaBase = tarifaBase,
            PesoBaseKg = pesoBaseKg,
            ValorKgAdicional = valorKgAdicional,
            TopeValorDeclarado = topeValorDeclarado,
            VolumenMaximoM3 = volumenMaximoM3,
            PorcentajeIva = porcentajeIva,
            Rangos = lista.AsReadOnly()
        };
    }
}

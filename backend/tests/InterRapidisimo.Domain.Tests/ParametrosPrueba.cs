using InterRapidisimo.Domain.Tarifas;

namespace InterRapidisimo.Domain.Tests;

/// <summary>Parámetros por defecto del enunciado (los mismos que siembra la infraestructura).</summary>
internal static class ParametrosPrueba
{
    public static ParametrosTarifa PorDefecto(decimal porcentajeIva = 19m, decimal tarifaBase = 45_000m) =>
        ParametrosTarifa.Crear(
            tarifaBase: tarifaBase,
            pesoBaseKg: 5m,
            valorKgAdicional: 2_000m,
            topeValorDeclarado: 1_500_000m,
            volumenMaximoM3: 1.2m,
            porcentajeIva: porcentajeIva,
            rangos:
            [
                new RangoRecargo("RVD_01", 0m, 100_000m, 1.0m),
                new RangoRecargo("RVD_02", 100_000m, 500_000m, 1.5m),
                new RangoRecargo("RVD_03", 500_000m, 750_000m, 2.5m),
                new RangoRecargo("RVD_04", 750_000m, 1_000_000m, 3.0m),
                new RangoRecargo("RVD_05", 1_000_000m, 1_500_000m, 4.0m),
            ]);
}

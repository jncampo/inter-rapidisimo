using InterRapidisimo.Domain.Comun;
using InterRapidisimo.Domain.Envios;
using InterRapidisimo.Domain.Tarifas;

namespace InterRapidisimo.Domain.Tests;

public class CalculadoraTarifaTests
{
    // ---------- Los 3 escenarios oficiales del enunciado ----------

    [Theory]
    [InlineData(4, 0.4, 0.3, 0.2, 80_000, 45_000.00, 1.0, 450.00, 45_450.00, 8_635.50, 54_085.50)]
    [InlineData(8, 0.5, 0.5, 0.4, 600_000, 51_000.00, 2.5, 1_275.00, 52_275.00, 9_932.25, 62_207.25)]
    [InlineData(15, 1.0, 1.0, 1.0, 1_200_000, 65_000.00, 4.0, 2_600.00, 67_600.00, 12_844.00, 80_444.00)]
    public void Liquidar_EscenariosDelEnunciado_CoincidenExactamente(
        double peso, double largo, double ancho, double alto, double valorDeclarado,
        double bruto, double porcentaje, double cargo, double subtotal, double iva, double total)
    {
        var dimensiones = Dimensiones.Crear((decimal)largo, (decimal)ancho, (decimal)alto);

        var resultado = CalculadoraTarifa.Liquidar((decimal)peso, (decimal)valorDeclarado, dimensiones, ParametrosPrueba.PorDefecto());

        Assert.Equal((decimal)bruto, resultado.ValorBruto);
        Assert.Equal((decimal)porcentaje, resultado.PorcentajeRecargo);
        Assert.Equal((decimal)cargo, resultado.CargoValorDeclarado);
        Assert.Equal((decimal)subtotal, resultado.Subtotal);
        Assert.Equal((decimal)iva, resultado.ValorIva);
        Assert.Equal((decimal)total, resultado.Total);
    }

    // ---------- Liquidación por peso ----------

    [Theory]
    [InlineData(0.1, 45_000)]
    [InlineData(5.0, 45_000)]   // límite exacto del peso base
    [InlineData(5.2, 47_000)]   // fracción de kilo se cobra completa
    [InlineData(6.0, 47_000)]
    [InlineData(6.01, 49_000)]
    public void CalcularValorBruto_AplicaTarifaBaseYKilosAdicionales(double peso, double esperado)
    {
        var bruto = CalculadoraTarifa.CalcularValorBruto((decimal)peso, ParametrosPrueba.PorDefecto());
        Assert.Equal((decimal)esperado, bruto);
    }

    // ---------- Rangos de valor declarado (límites) ----------

    [Theory]
    [InlineData(100_000, 1.0)]
    [InlineData(100_001, 1.5)]
    [InlineData(500_000, 1.5)]
    [InlineData(500_001, 2.5)]
    [InlineData(750_001, 3.0)]
    [InlineData(1_000_001, 4.0)]
    [InlineData(1_500_000, 4.0)]
    public void Liquidar_SeleccionaElPorcentajeSegunElRango(double valorDeclarado, double porcentajeEsperado)
    {
        var resultado = CalculadoraTarifa.Liquidar(1m, (decimal)valorDeclarado, Dimensiones.Crear(0.1m, 0.1m, 0.1m), ParametrosPrueba.PorDefecto());
        Assert.Equal((decimal)porcentajeEsperado, resultado.PorcentajeRecargo);
    }

    // ---------- Escenarios de rechazo obligatorios ----------

    [Fact]
    public void Liquidar_ValorDeclaradoSuperiorAlTope_BloqueaLaVenta()
    {
        var ex = Assert.Throws<ReglaNegocioException>(() =>
            CalculadoraTarifa.Liquidar(4m, 1_500_001m, Dimensiones.Crear(0.4m, 0.3m, 0.2m), ParametrosPrueba.PorDefecto()));

        Assert.Equal(CodigosError.ValorDeclaradoExcedido, ex.Codigo);
    }

    [Fact]
    public void Liquidar_VolumenSuperiorAlLimite_BloqueaLaVenta()
    {
        // 1.5 x 1.0 x 0.9 = 1.35 m³ (ejemplo del enunciado)
        var ex = Assert.Throws<ReglaNegocioException>(() =>
            CalculadoraTarifa.Liquidar(4m, 80_000m, Dimensiones.Crear(1.5m, 1.0m, 0.9m), ParametrosPrueba.PorDefecto()));

        Assert.Equal(CodigosError.VolumenExcedido, ex.Codigo);
    }

    [Fact]
    public void Liquidar_VolumenDe121_BloqueaLaVenta()
    {
        var ex = Assert.Throws<ReglaNegocioException>(() =>
            CalculadoraTarifa.Liquidar(4m, 80_000m, Dimensiones.Crear(1.1m, 1.1m, 1.0m), ParametrosPrueba.PorDefecto()));

        Assert.Equal(CodigosError.VolumenExcedido, ex.Codigo);
    }

    [Fact]
    public void Liquidar_VolumenExactamenteEnElLimite_PermiteLaVenta()
    {
        var resultado = CalculadoraTarifa.Liquidar(4m, 80_000m, Dimensiones.Crear(1.2m, 1.0m, 1.0m), ParametrosPrueba.PorDefecto());
        Assert.Equal(54_085.50m, resultado.Total);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Liquidar_PesoNoPositivo_EsDatoInvalido(double peso)
    {
        Assert.Throws<DatoInvalidoException>(() =>
            CalculadoraTarifa.Liquidar((decimal)peso, 80_000m, Dimensiones.Crear(0.4m, 0.3m, 0.2m), ParametrosPrueba.PorDefecto()));
    }

    [Fact]
    public void Dimensiones_ConValorCero_EsDatoInvalido()
    {
        Assert.Throws<DatoInvalidoException>(() => Dimensiones.Crear(0m, 0.3m, 0.2m));
    }

    // ---------- Parametrización: los valores vienen de BD, no del código ----------

    [Fact]
    public void Liquidar_UsaLosParametrosRecibidos_NoValoresQuemados()
    {
        // Si el evaluador cambia en BD la tarifa base a 50.000 y el IVA a 16 %, el cálculo debe reflejarlo.
        var parametros = ParametrosPrueba.PorDefecto(porcentajeIva: 16m, tarifaBase: 50_000m);

        var resultado = CalculadoraTarifa.Liquidar(4m, 80_000m, Dimensiones.Crear(0.4m, 0.3m, 0.2m), parametros);

        Assert.Equal(50_000m, resultado.ValorBruto);
        Assert.Equal(500m, resultado.CargoValorDeclarado);
        Assert.Equal(50_500m, resultado.Subtotal);
        Assert.Equal(8_080m, resultado.ValorIva);
        Assert.Equal(58_580m, resultado.Total);
    }

    [Fact]
    public void ParametrosTarifa_ConRangosSuperpuestos_EsConfiguracionInvalida()
    {
        Assert.Throws<ConfiguracionInvalidaException>(() => ParametrosTarifa.Crear(45_000m, 5m, 2_000m, 1_500_000m, 1.2m, 19m,
        [
            new RangoRecargo("A", 0m, 200_000m, 1m),
            new RangoRecargo("B", 100_000m, 500_000m, 1.5m),
        ]));
    }
}

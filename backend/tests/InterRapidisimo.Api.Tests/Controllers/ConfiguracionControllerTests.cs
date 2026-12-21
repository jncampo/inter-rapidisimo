using InterRapidisimo.Api.Controllers;
using InterRapidisimo.Application.Tarifas;
using InterRapidisimo.Domain.Comun;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace InterRapidisimo.Api.Tests.Controllers;

public class ConfiguracionControllerTests
{
    private readonly Mock<IObtenerConfiguracionTarifa> _obtenerConfiguracion = new(MockBehavior.Strict);
    private readonly ConfiguracionController _controlador;

    public ConfiguracionControllerTests() => _controlador = new ConfiguracionController(_obtenerConfiguracion.Object);

    [Fact]
    public async Task Tarifas_DevuelveOkConLosParametrosVigentes()
    {
        // Arrange
        var configuracion = new ConfiguracionTarifaDto(45_000m, 5m, 2_000m, 1_500_000m, 1.2m, 19m,
        [
            new RangoRecargoDto("RVD_01", 0m, 100_000m, 1.0m),
            new RangoRecargoDto("RVD_05", 1_000_000m, 1_500_000m, 4.0m),
        ]);
        _obtenerConfiguracion.Setup(c => c.EjecutarAsync(It.IsAny<CancellationToken>())).ReturnsAsync(configuracion);

        // Act
        var respuesta = await _controlador.Tarifas(CancellationToken.None);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(respuesta.Result);
        var valor = Assert.IsType<ConfiguracionTarifaDto>(ok.Value);
        Assert.Equal(45_000m, valor.TarifaBase);
        Assert.Equal(19m, valor.PorcentajeIva);
        Assert.Equal(2, valor.Rangos.Count);
        _obtenerConfiguracion.Verify(c => c.EjecutarAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Tarifas_ConfiguracionInvalida_PropagaLaExcepcionAlManejadorGlobal()
    {
        // El controlador no tiene try/catch: el error lo traduce ManejadorGlobalExcepciones (HTTP 500).
        _obtenerConfiguracion
            .Setup(c => c.EjecutarAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ConfiguracionInvalidaException("Falta el parámetro de negocio 'PORCENTAJE_IVA'."));

        await Assert.ThrowsAsync<ConfiguracionInvalidaException>(() => _controlador.Tarifas(CancellationToken.None));
    }
}

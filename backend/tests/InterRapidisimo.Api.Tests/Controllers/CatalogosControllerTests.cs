using InterRapidisimo.Api.Controllers;
using InterRapidisimo.Application.Catalogos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace InterRapidisimo.Api.Tests.Controllers;

public class CatalogosControllerTests
{
    // Strict: falla si el controlador llama algo que la prueba no configuró.
    private readonly Mock<IConsultarCatalogos> _catalogos = new(MockBehavior.Strict);
    private readonly CatalogosController _controlador;

    public CatalogosControllerTests() => _controlador = new CatalogosController(_catalogos.Object);

    [Fact]
    public async Task Ciudades_DevuelveOkConElCatalogoDelCasoDeUso()
    {
        // Arrange
        IReadOnlyList<CiudadDto> ciudades =
        [
            new("11001", "Bogotá D.C.", "Bogotá D.C."),
            new("05001", "Medellín", "Antioquia"),
        ];
        _catalogos.Setup(c => c.CiudadesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(ciudades);

        // Act
        var respuesta = await _controlador.Ciudades(CancellationToken.None);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(respuesta.Result);
        Assert.Equal(StatusCodes.Status200OK, ok.StatusCode);
        Assert.Same(ciudades, ok.Value);
        _catalogos.Verify(c => c.CiudadesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Ciudades_PasaElCancellationTokenAlCasoDeUso()
    {
        using var cancelacion = new CancellationTokenSource();
        _catalogos.Setup(c => c.CiudadesAsync(cancelacion.Token)).ReturnsAsync(Array.Empty<CiudadDto>());

        await _controlador.Ciudades(cancelacion.Token);

        _catalogos.Verify(c => c.CiudadesAsync(cancelacion.Token), Times.Once);
    }

    [Fact]
    public async Task TiposDocumento_DevuelveOkConLosCuatroTipos()
    {
        IReadOnlyList<TipoDocumentoDto> tipos =
        [
            new("CC", "Cédula de ciudadanía"),
            new("CE", "Cédula de extranjería"),
            new("NIT", "NIT"),
            new("PA", "Pasaporte"),
        ];
        _catalogos.Setup(c => c.TiposDocumentoAsync(It.IsAny<CancellationToken>())).ReturnsAsync(tipos);

        var respuesta = await _controlador.TiposDocumento(CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(respuesta.Result);
        var valor = Assert.IsAssignableFrom<IReadOnlyList<TipoDocumentoDto>>(ok.Value);
        Assert.Equal(4, valor.Count);
        _catalogos.Verify(c => c.TiposDocumentoAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}

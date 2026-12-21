using InterRapidisimo.Api.Controllers;
using InterRapidisimo.Application.Envios;
using InterRapidisimo.Domain.Comun;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace InterRapidisimo.Api.Tests.Controllers;

public class EnviosControllerTests
{
    private readonly Mock<IRegistrarEnvio> _registrarEnvio = new(MockBehavior.Strict);
    private readonly Mock<IConsultarEnvios> _consultarEnvios = new(MockBehavior.Strict);
    private readonly EnviosController _controlador;

    public EnviosControllerTests() =>
        _controlador = new EnviosController(_registrarEnvio.Object, _consultarEnvios.Object);

    // ---------- POST /api/envios ----------

    [Fact]
    public async Task Registrar_DevuelveCreatedConElNumeroDeRemesaYLaRutaDeConsulta()
    {
        // Arrange
        var envio = DatosPrueba.Envio(1_000_001);
        _registrarEnvio
            .Setup(r => r.EjecutarAsync(It.IsAny<RegistrarEnvioComando>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(envio);

        // Act
        var respuesta = await _controlador.Registrar(DatosPrueba.Solicitud(), CancellationToken.None);

        // Assert
        var creado = Assert.IsType<CreatedAtActionResult>(respuesta.Result);
        Assert.Equal(StatusCodes.Status201Created, creado.StatusCode);
        Assert.Equal(nameof(EnviosController.Obtener), creado.ActionName);
        Assert.Equal(1_000_001L, creado.RouteValues!["numeroRemesa"]);
        Assert.Same(envio, creado.Value);
    }

    [Fact]
    public async Task Registrar_TraduceLaSolicitudHttpAlComandoDelCasoDeUso()
    {
        // Arrange: se captura el comando que recibe el caso de uso para verificar el mapeo.
        RegistrarEnvioComando? comando = null;
        _registrarEnvio
            .Setup(r => r.EjecutarAsync(It.IsAny<RegistrarEnvioComando>(), It.IsAny<CancellationToken>()))
            .Callback<RegistrarEnvioComando, CancellationToken>((c, _) => comando = c)
            .ReturnsAsync(DatosPrueba.Envio());

        // Act
        await _controlador.Registrar(DatosPrueba.Solicitud(), CancellationToken.None);

        // Assert
        Assert.NotNull(comando);
        Assert.Equal("CC", comando.Remitente.TipoDocumento);
        Assert.Equal("1020304050", comando.Remitente.NumeroDocumento);
        Assert.Equal("María", comando.Remitente.PrimerNombre);
        Assert.Null(comando.Remitente.SegundoNombre);
        Assert.Equal("11001", comando.Remitente.CiudadDane);
        Assert.Equal("Andrés", comando.Destinatario.SegundoNombre);
        Assert.Equal("05001", comando.Destinatario.CiudadDane);
        Assert.Equal(0.5m, comando.Paquete.LargoM);
        Assert.Equal(0.4m, comando.Paquete.AltoM);
        Assert.Equal(8m, comando.Paquete.PesoKg);
        Assert.Equal(600_000m, comando.Paquete.ValorDeclarado);
        _registrarEnvio.Verify(r => r.EjecutarAsync(It.IsAny<RegistrarEnvioComando>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(CodigosError.ValorDeclaradoExcedido)]
    [InlineData(CodigosError.VolumenExcedido)]
    public async Task Registrar_VentaBloqueada_PropagaLaReglaDeNegocioAlManejadorGlobal(string codigo)
    {
        // El bloqueo lo decide el dominio; el controlador no lo atrapa (el manejador global lo convierte en 422).
        _registrarEnvio
            .Setup(r => r.EjecutarAsync(It.IsAny<RegistrarEnvioComando>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ReglaNegocioException(codigo, "Venta bloqueada."));

        var ex = await Assert.ThrowsAsync<ReglaNegocioException>(
            () => _controlador.Registrar(DatosPrueba.Solicitud(), CancellationToken.None));

        Assert.Equal(codigo, ex.Codigo);
    }

    [Fact]
    public async Task Registrar_DatoInvalido_PropagaLaExcepcionAlManejadorGlobal()
    {
        _registrarEnvio
            .Setup(r => r.EjecutarAsync(It.IsAny<RegistrarEnvioComando>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new DatoInvalidoException("remitente.ciudadDane", "La ciudad seleccionada no existe en el catálogo."));

        var ex = await Assert.ThrowsAsync<DatoInvalidoException>(
            () => _controlador.Registrar(DatosPrueba.Solicitud(), CancellationToken.None));

        Assert.Equal("remitente.ciudadDane", ex.Campo);
    }

    // ---------- GET /api/envios ----------

    [Fact]
    public async Task Listar_DevuelveOkConLasVentas()
    {
        IReadOnlyList<EnvioDetalleDto> ventas = [DatosPrueba.Envio(1_000_002), DatosPrueba.Envio(1_000_001)];
        _consultarEnvios.Setup(c => c.ListarAsync(It.IsAny<CancellationToken>())).ReturnsAsync(ventas);

        var respuesta = await _controlador.Listar(CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(respuesta.Result);
        var valor = Assert.IsAssignableFrom<IReadOnlyList<EnvioDetalleDto>>(ok.Value);
        Assert.Equal(new[] { 1_000_002L, 1_000_001L }, valor.Select(v => v.NumeroRemesa));
        _consultarEnvios.Verify(c => c.ListarAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Listar_SinVentas_DevuelveOkConListaVacia()
    {
        _consultarEnvios.Setup(c => c.ListarAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Array.Empty<EnvioDetalleDto>());

        var respuesta = await _controlador.Listar(CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(respuesta.Result);
        Assert.Empty(Assert.IsAssignableFrom<IReadOnlyList<EnvioDetalleDto>>(ok.Value));
    }

    // ---------- GET /api/envios/{numeroRemesa} ----------

    [Fact]
    public async Task Obtener_RemesaExistente_DevuelveOkConElDetalle()
    {
        var envio = DatosPrueba.Envio(1_000_001);
        _consultarEnvios.Setup(c => c.ObtenerAsync(1_000_001, It.IsAny<CancellationToken>())).ReturnsAsync(envio);

        var respuesta = await _controlador.Obtener(1_000_001, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(respuesta.Result);
        var valor = Assert.IsType<EnvioDetalleDto>(ok.Value);
        Assert.Equal(62_207.25m, valor.Liquidacion.Total);
        Assert.Equal("María Peña", valor.Remitente.NombreCompleto); // la factura va a nombre del remitente
        _consultarEnvios.Verify(c => c.ObtenerAsync(1_000_001, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Obtener_RemesaInexistente_PropagaNoEncontrado()
    {
        _consultarEnvios
            .Setup(c => c.ObtenerAsync(999, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new RecursoNoEncontradoException("No existe la remesa 999."));

        await Assert.ThrowsAsync<RecursoNoEncontradoException>(() => _controlador.Obtener(999, CancellationToken.None));
    }
}

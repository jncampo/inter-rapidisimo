using InterRapidisimo.Api.Configuracion;
using InterRapidisimo.Application.Comun;
using InterRapidisimo.Domain.Comun;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace InterRapidisimo.Api.Tests.Configuracion;

/// <summary>
/// Completa las pruebas de los controladores: verifica que cada excepción que ellos propagan
/// termine en el código HTTP semántico y en un ProblemDetails con su "codigo".
/// </summary>
public class ManejadorGlobalExcepcionesTests
{
    public static TheoryData<Exception, int, string> Casos => new()
    {
        { new DatoInvalidoException("paquete.pesoKg", "El peso debe ser mayor que 0."), 400, "DATO_INVALIDO" },
        { new AutenticacionFallidaException(), 401, "CREDENCIALES_INVALIDAS" },
        { new UnauthorizedAccessException(), 403, "ACCESO_DENEGADO" },
        { new RecursoNoEncontradoException("No existe la remesa 999."), 404, "NO_ENCONTRADO" },
        { new ReglaNegocioException(CodigosError.ValorDeclaradoExcedido, "Venta bloqueada."), 422, CodigosError.ValorDeclaradoExcedido },
        { new ReglaNegocioException(CodigosError.VolumenExcedido, "Venta bloqueada."), 422, CodigosError.VolumenExcedido },
        { new ConfiguracionInvalidaException("Falta un parámetro."), 500, "CONFIGURACION_INVALIDA" },
        { new InvalidOperationException("Error inesperado."), 500, "ERROR_INTERNO" },
    };

    [Theory]
    [MemberData(nameof(Casos))]
    public async Task TryHandleAsync_TraduceLaExcepcionAlCodigoHttpSemantico(Exception excepcion, int estadoEsperado, string codigoEsperado)
    {
        // Arrange
        var problemDetails = new ProblemDetailsServiceFalso();
        var manejador = CrearManejador(problemDetails, entorno: "Production");
        var contexto = new DefaultHttpContext();
        contexto.Request.Path = "/api/envios";

        // Act
        var manejado = await manejador.TryHandleAsync(contexto, excepcion, CancellationToken.None);

        // Assert
        Assert.True(manejado);
        Assert.Equal(estadoEsperado, contexto.Response.StatusCode);
        var problema = Assert.IsType<Microsoft.AspNetCore.Mvc.ProblemDetails>(problemDetails.Ultimo?.ProblemDetails);
        Assert.Equal(estadoEsperado, problema.Status);
        Assert.Equal(codigoEsperado, problema.Extensions["codigo"]);
        Assert.Equal("/api/envios", problema.Instance);
    }

    [Fact]
    public async Task TryHandleAsync_DatoInvalido_IncluyeElCampoConError()
    {
        var problemDetails = new ProblemDetailsServiceFalso();
        var manejador = CrearManejador(problemDetails, entorno: "Production");

        await manejador.TryHandleAsync(new DefaultHttpContext(),
            new DatoInvalidoException("remitente.telefono", "El teléfono debe tener entre 7 y 10 dígitos."), CancellationToken.None);

        var errores = Assert.IsType<Dictionary<string, string[]>>(problemDetails.Ultimo!.ProblemDetails.Extensions["errors"]);
        Assert.True(errores.ContainsKey("remitente.telefono"));
    }

    [Fact]
    public async Task TryHandleAsync_ErrorInesperadoEnProduccion_NoExponeElDetalleInterno()
    {
        var problemDetails = new ProblemDetailsServiceFalso();
        var manejador = CrearManejador(problemDetails, entorno: "Production");

        await manejador.TryHandleAsync(new DefaultHttpContext(),
            new InvalidOperationException("Cadena de conexión: Server=secreto"), CancellationToken.None);

        Assert.DoesNotContain("secreto", problemDetails.Ultimo!.ProblemDetails.Detail);
    }

    [Fact]
    public async Task TryHandleAsync_ErrorInesperadoEnDesarrollo_MuestraElMensaje()
    {
        var problemDetails = new ProblemDetailsServiceFalso();
        var manejador = CrearManejador(problemDetails, entorno: "Development");

        await manejador.TryHandleAsync(new DefaultHttpContext(), new InvalidOperationException("detalle técnico"), CancellationToken.None);

        Assert.Equal("detalle técnico", problemDetails.Ultimo!.ProblemDetails.Detail);
    }

    private static ManejadorGlobalExcepciones CrearManejador(IProblemDetailsService problemDetails, string entorno)
    {
        var host = new Mock<IHostEnvironment>();
        host.SetupGet(h => h.EnvironmentName).Returns(entorno);
        return new ManejadorGlobalExcepciones(problemDetails, host.Object, NullLogger<ManejadorGlobalExcepciones>.Instance);
    }

    /// <summary>
    /// Doble de prueba escrito a mano: IProblemDetailsService tiene un método por defecto (TryWriteAsync)
    /// y un "fake" simple que guarda el último contexto es más claro que configurarlo con Moq.
    /// </summary>
    private sealed class ProblemDetailsServiceFalso : IProblemDetailsService
    {
        public ProblemDetailsContext? Ultimo { get; private set; }

        public ValueTask WriteAsync(ProblemDetailsContext context)
        {
            Ultimo = context;
            return ValueTask.CompletedTask;
        }

        public ValueTask<bool> TryWriteAsync(ProblemDetailsContext context)
        {
            Ultimo = context;
            return ValueTask.FromResult(true);
        }
    }
}

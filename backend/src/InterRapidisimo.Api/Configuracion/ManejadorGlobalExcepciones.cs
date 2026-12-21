using InterRapidisimo.Application.Comun;
using InterRapidisimo.Domain.Comun;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace InterRapidisimo.Api.Configuracion;

/// <summary>
/// Traduce cualquier excepción a ProblemDetails (RFC 7807) con el código HTTP semántico.
/// Los controladores no tienen try/catch: el flujo feliz queda limpio.
/// </summary>
public sealed class ManejadorGlobalExcepciones(
    IProblemDetailsService problemDetails,
    IHostEnvironment entorno,
    ILogger<ManejadorGlobalExcepciones> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext contexto, Exception excepcion, CancellationToken ct)
    {
        var (estado, titulo, codigo) = excepcion switch
        {
            DatoInvalidoException e => (StatusCodes.Status400BadRequest, "Datos inválidos", e.Codigo),
            AutenticacionFallidaException => (StatusCodes.Status401Unauthorized, "No autenticado", "CREDENCIALES_INVALIDAS"),
            UnauthorizedAccessException => (StatusCodes.Status403Forbidden, "Acceso denegado", "ACCESO_DENEGADO"),
            RecursoNoEncontradoException e => (StatusCodes.Status404NotFound, "Recurso no encontrado", e.Codigo),
            ReglaNegocioException e => (StatusCodes.Status422UnprocessableEntity, "Regla de negocio incumplida", e.Codigo),
            ConfiguracionInvalidaException e => (StatusCodes.Status500InternalServerError, "Configuración de negocio inválida", e.Codigo),
            _ => (StatusCodes.Status500InternalServerError, "Error interno del servidor", "ERROR_INTERNO")
        };

        if (estado >= 500)
            logger.LogError(excepcion, "Error no controlado procesando {Ruta}", contexto.Request.Path);
        else
            logger.LogWarning("Petición rechazada ({Estado} {Codigo}): {Mensaje}", estado, codigo, excepcion.Message);

        // En producción no se exponen detalles de errores inesperados.
        var detalle = estado == StatusCodes.Status500InternalServerError
                      && excepcion is not ConfiguracionInvalidaException
                      && !entorno.IsDevelopment()
            ? "Ocurrió un error inesperado. Intente de nuevo o contacte al administrador."
            : excepcion.Message;

        var problema = new ProblemDetails
        {
            Status = estado,
            Title = titulo,
            Detail = detalle,
            Type = $"https://httpstatuses.io/{estado}",
            Instance = contexto.Request.Path
        };
        problema.Extensions["codigo"] = codigo;

        if (excepcion is DatoInvalidoException dato)
            problema.Extensions["errors"] = new Dictionary<string, string[]> { [dato.Campo] = [dato.Message] };

        contexto.Response.StatusCode = estado;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = contexto,
            ProblemDetails = problema,
            Exception = excepcion
        });
    }
}

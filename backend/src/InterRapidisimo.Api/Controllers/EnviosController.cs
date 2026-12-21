using InterRapidisimo.Api.Contratos;
using InterRapidisimo.Application.Envios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InterRapidisimo.Api.Controllers;

/// <summary>HU-02 a HU-05: registro de ventas, remesa, factura y reporte.</summary>
[ApiController]
[Authorize]
[Route("api/envios")]
[Produces("application/json")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
public sealed class EnviosController(IRegistrarEnvio registrarEnvio, IConsultarEnvios consultarEnvios) : ControllerBase
{
    /// <summary>Registra la venta: valida, liquida en el dominio y asigna el número de remesa.</summary>
    /// <response code="201">Venta registrada. Incluye número de remesa y liquidación.</response>
    /// <response code="400">Datos de entrada inválidos.</response>
    /// <response code="422">Venta bloqueada: valor declarado o volumen por encima del límite.</response>
    [HttpPost]
    [ProducesResponseType<EnvioDetalleDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<EnvioDetalleDto>> Registrar(RegistrarEnvioSolicitud solicitud, CancellationToken ct)
    {
        var envio = await registrarEnvio.EjecutarAsync(solicitud.AComando(), ct);
        return CreatedAtAction(nameof(Obtener), new { numeroRemesa = envio.NumeroRemesa }, envio);
    }

    /// <summary>Reporte de ventas (grid), de la más reciente a la más antigua.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<EnvioDetalleDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<EnvioDetalleDto>>> Listar(CancellationToken ct) =>
        Ok(await consultarEnvios.ListarAsync(ct));

    /// <summary>Detalle de una remesa (para imprimir guía o factura).</summary>
    [HttpGet("{numeroRemesa:long}")]
    [ProducesResponseType<EnvioDetalleDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EnvioDetalleDto>> Obtener(long numeroRemesa, CancellationToken ct) =>
        Ok(await consultarEnvios.ObtenerAsync(numeroRemesa, ct));
}

using InterRapidisimo.Application.Tarifas;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InterRapidisimo.Api.Controllers;

/// <summary>HU-03: parámetros vigentes para el pre-cálculo reactivo del frontend.</summary>
[ApiController]
[Authorize]
[Route("api/configuracion")]
[Produces("application/json")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
public sealed class ConfiguracionController(IObtenerConfiguracionTarifa obtenerConfiguracion) : ControllerBase
{
    [HttpGet("tarifas")]
    [ProducesResponseType<ConfiguracionTarifaDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ConfiguracionTarifaDto>> Tarifas(CancellationToken ct) =>
        Ok(await obtenerConfiguracion.EjecutarAsync(ct));
}

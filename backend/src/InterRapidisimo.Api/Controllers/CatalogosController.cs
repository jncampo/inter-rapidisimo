using InterRapidisimo.Application.Catalogos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InterRapidisimo.Api.Controllers;

/// <summary>Catálogos para las listas desplegables del formulario.</summary>
[ApiController]
[Authorize]
[Route("api/catalogos")]
[Produces("application/json")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
public sealed class CatalogosController(IConsultarCatalogos catalogos) : ControllerBase
{
    [HttpGet("ciudades")]
    [ProducesResponseType<IReadOnlyList<CiudadDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CiudadDto>>> Ciudades(CancellationToken ct) =>
        Ok(await catalogos.CiudadesAsync(ct));

    [HttpGet("tipos-documento")]
    [ProducesResponseType<IReadOnlyList<TipoDocumentoDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TipoDocumentoDto>>> TiposDocumento(CancellationToken ct) =>
        Ok(await catalogos.TiposDocumentoAsync(ct));
}

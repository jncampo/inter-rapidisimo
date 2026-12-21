using InterRapidisimo.Api.Contratos;
using InterRapidisimo.Application.Autenticacion;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InterRapidisimo.Api.Controllers;

/// <summary>HU-01: autenticación y emisión de JWT.</summary>
[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public sealed class AuthController(IAutenticarUsuario autenticarUsuario) : ControllerBase
{
    /// <summary>Valida credenciales y devuelve un JWT firmado.</summary>
    /// <remarks>Usuario de prueba: <c>operador</c> / <c>Inter2026*</c></remarks>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType<LoginResultado>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResultado>> Login(LoginSolicitud solicitud, CancellationToken ct) =>
        Ok(await autenticarUsuario.EjecutarAsync(new LoginComando(solicitud.Usuario, solicitud.Contrasena), ct));
}

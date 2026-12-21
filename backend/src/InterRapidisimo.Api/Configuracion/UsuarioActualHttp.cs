using InterRapidisimo.Application.Puertos;
using Microsoft.IdentityModel.JsonWebTokens;

namespace InterRapidisimo.Api.Configuracion;

/// <summary>Adaptador de entrada: obtiene el usuario autenticado a partir del claim "sub" del JWT.</summary>
public sealed class UsuarioActualHttp(IHttpContextAccessor accesor) : IUsuarioActual
{
    public int Id =>
        int.TryParse(accesor.HttpContext?.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out var id)
            ? id
            : throw new UnauthorizedAccessException("No hay un usuario autenticado en la petición.");
}

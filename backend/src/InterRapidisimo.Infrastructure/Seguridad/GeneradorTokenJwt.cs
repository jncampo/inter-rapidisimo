using System.Text;
using InterRapidisimo.Application.Puertos;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace InterRapidisimo.Infrastructure.Seguridad;

/// <summary>Emite JWT firmados (HS256) con issuer, audience, expiración y claims del usuario.</summary>
internal sealed class GeneradorTokenJwt(IOptions<OpcionesJwt> opciones, TimeProvider reloj) : IGeneradorToken
{
    private readonly OpcionesJwt _opciones = opciones.Value;
    private readonly JsonWebTokenHandler _handler = new();

    public TokenGenerado Generar(UsuarioCredenciales usuario)
    {
        var ahora = reloj.GetUtcNow().UtcDateTime;
        var expira = ahora.AddMinutes(_opciones.MinutosExpiracion);

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _opciones.Emisor,
            Audience = _opciones.Audiencia,
            IssuedAt = ahora,
            NotBefore = ahora,
            Expires = expira,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opciones.ClaveFirma)), SecurityAlgorithms.HmacSha256),
            Claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Sub] = usuario.Id.ToString(),
                [JwtRegisteredClaimNames.UniqueName] = usuario.NombreUsuario,
                [JwtRegisteredClaimNames.Name] = usuario.NombreCompleto,
                [ClaimsJwt.Rol] = usuario.Rol,
                [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString("N")
            }
        };

        return new TokenGenerado(_handler.CreateToken(descriptor), expira);
    }
}

public static class ClaimsJwt
{
    public const string Rol = "role";
}

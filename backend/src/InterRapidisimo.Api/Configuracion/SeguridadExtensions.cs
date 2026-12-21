using System.Text;
using InterRapidisimo.Infrastructure.Seguridad;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace InterRapidisimo.Api.Configuracion;

public static class SeguridadExtensions
{
    public static IServiceCollection AddSeguridadJwt(this IServiceCollection services, IConfiguration configuration)
    {
        var jwt = configuration.GetSection(OpcionesJwt.Seccion).Get<OpcionesJwt>()
                  ?? throw new InvalidOperationException("Falta la sección 'Jwt' en la configuración.");

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(o =>
            {
                o.MapInboundClaims = false; // conserva los nombres estándar: sub, name, role
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Emisor,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audiencia,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.ClaveFirma)),
                    ValidateLifetime = true,
                    RequireExpirationTime = true,
                    ClockSkew = TimeSpan.Zero, // el token vence exactamente a la hora indicada
                    NameClaimType = JwtRegisteredClaimNames.UniqueName,
                    RoleClaimType = ClaimsJwt.Rol
                };

                // 401/403 también responden con ProblemDetails (RFC 7807), igual que el resto de errores.
                o.Events = new JwtBearerEvents
                {
                    OnChallenge = async ctx =>
                    {
                        ctx.HandleResponse();
                        var expirado = ctx.AuthenticateFailure is SecurityTokenExpiredException;
                        await EscribirProblemaAsync(ctx.HttpContext, StatusCodes.Status401Unauthorized, "No autorizado",
                            expirado ? "La sesión expiró. Inicie sesión nuevamente." : "Token ausente o inválido.",
                            expirado ? "TOKEN_EXPIRADO" : "TOKEN_INVALIDO");
                    },
                    OnForbidden = ctx => EscribirProblemaAsync(ctx.HttpContext, StatusCodes.Status403Forbidden,
                        "Acceso denegado", "No tiene permisos para esta operación.", "ACCESO_DENEGADO")
                };
            });

        // Política de respaldo: todo endpoint exige JWT salvo los marcados con [AllowAnonymous].
        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

        return services;
    }

    private static async Task EscribirProblemaAsync(HttpContext http, int estado, string titulo, string detalle, string codigo)
    {
        http.Response.StatusCode = estado;
        var servicio = http.RequestServices.GetRequiredService<IProblemDetailsService>();
        var problema = new ProblemDetails
        {
            Status = estado,
            Title = titulo,
            Detail = detalle,
            Type = $"https://httpstatuses.io/{estado}",
            Instance = http.Request.Path
        };
        problema.Extensions["codigo"] = codigo;
        await servicio.WriteAsync(new ProblemDetailsContext { HttpContext = http, ProblemDetails = problema });
    }
}

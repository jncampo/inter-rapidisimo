using System.ComponentModel.DataAnnotations;

namespace InterRapidisimo.Infrastructure.Seguridad;

/// <summary>Sección "Jwt" de appsettings. Se valida al arrancar la aplicación.</summary>
public sealed class OpcionesJwt
{
    public const string Seccion = "Jwt";

    [Required] public string Emisor { get; set; } = string.Empty;
    [Required] public string Audiencia { get; set; } = string.Empty;

    /// <summary>Clave HMAC-SHA256: mínimo 32 caracteres (256 bits).</summary>
    [Required, MinLength(32)] public string ClaveFirma { get; set; } = string.Empty;

    [Range(1, 1440)] public int MinutosExpiracion { get; set; } = 60;
}

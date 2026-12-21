using System.ComponentModel.DataAnnotations;
using InterRapidisimo.Application.Envios;
using InterRapidisimo.Domain.Comun;

namespace InterRapidisimo.Api.Contratos;

// Contratos de entrada del adaptador HTTP. Primera barrera de validación (HTTP 400 automático con [ApiController]).
// El dominio vuelve a validar: estas reglas existen para dar errores tempranos y claros, no para reemplazarlo.

public sealed class LoginSolicitud
{
    [Required(ErrorMessage = "El usuario es obligatorio.")]
    [StringLength(50)]
    public string Usuario { get; init; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [StringLength(100)]
    public string Contrasena { get; init; } = string.Empty;
}

public sealed class PersonaSolicitud
{
    [Required(ErrorMessage = "El tipo de documento es obligatorio.")]
    [RegularExpression("^(CC|CE|NIT|PA)$", ErrorMessage = "El tipo de documento debe ser CC, CE, NIT o PA.")]
    public string TipoDocumento { get; init; } = string.Empty;

    [Required(ErrorMessage = "El número de documento es obligatorio.")]
    [StringLength(20)]
    [RegularExpression(Patrones.NumeroDocumento, ErrorMessage = "El número de documento solo admite letras y números.")]
    public string NumeroDocumento { get; init; } = string.Empty;

    [Required(ErrorMessage = "El primer nombre es obligatorio.")]
    [StringLength(50)]
    [RegularExpression(Patrones.SoloLetras, ErrorMessage = "El primer nombre solo admite letras.")]
    public string PrimerNombre { get; init; } = string.Empty;

    [StringLength(50)]
    [RegularExpression(Patrones.SoloLetras, ErrorMessage = "El segundo nombre solo admite letras.")]
    public string? SegundoNombre { get; init; }

    [Required(ErrorMessage = "El primer apellido es obligatorio.")]
    [StringLength(50)]
    [RegularExpression(Patrones.SoloLetras, ErrorMessage = "El primer apellido solo admite letras.")]
    public string PrimerApellido { get; init; } = string.Empty;

    [StringLength(50)]
    [RegularExpression(Patrones.SoloLetras, ErrorMessage = "El segundo apellido solo admite letras.")]
    public string? SegundoApellido { get; init; }

    [Required(ErrorMessage = "La ciudad es obligatoria.")]
    [RegularExpression(Patrones.CodigoDane, ErrorMessage = "La ciudad no es válida.")]
    public string CiudadDane { get; init; } = string.Empty;

    [Required(ErrorMessage = "La dirección es obligatoria.")]
    [StringLength(150)]
    [RegularExpression(Patrones.Direccion, ErrorMessage = "La dirección contiene caracteres no permitidos.")]
    public string Direccion { get; init; } = string.Empty;

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [RegularExpression(Patrones.Telefono, ErrorMessage = "El teléfono debe tener entre 7 y 10 dígitos.")]
    public string Telefono { get; init; } = string.Empty;

    public PersonaComando AComando() => new(TipoDocumento, NumeroDocumento, PrimerNombre, SegundoNombre,
        PrimerApellido, SegundoApellido, CiudadDane, Direccion, Telefono);
}

public sealed class PaqueteSolicitud
{
    [Range(typeof(decimal), "0.001", "100", ErrorMessage = "El largo debe ser mayor que 0 (en metros).", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    public decimal LargoM { get; init; }

    [Range(typeof(decimal), "0.001", "100", ErrorMessage = "El ancho debe ser mayor que 0 (en metros).", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    public decimal AnchoM { get; init; }

    [Range(typeof(decimal), "0.001", "100", ErrorMessage = "El alto debe ser mayor que 0 (en metros).", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    public decimal AltoM { get; init; }

    [Range(typeof(decimal), "0.001", "100000", ErrorMessage = "El peso debe ser mayor que 0 (en kg).", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    public decimal PesoKg { get; init; }

    /// <summary>El tope (por defecto 1.500.000) es una regla de negocio parametrizada: lo valida el dominio (HTTP 422).</summary>
    [Range(typeof(decimal), "1", "999999999999", ErrorMessage = "El valor declarado debe ser mayor que 0.", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    public decimal ValorDeclarado { get; init; }
}

public sealed class RegistrarEnvioSolicitud
{
    [Required] public PersonaSolicitud Remitente { get; init; } = null!;
    [Required] public PersonaSolicitud Destinatario { get; init; } = null!;
    [Required] public PaqueteSolicitud Paquete { get; init; } = null!;

    public RegistrarEnvioComando AComando() => new(
        Remitente.AComando(),
        Destinatario.AComando(),
        new PaqueteComando(Paquete.LargoM, Paquete.AnchoM, Paquete.AltoM, Paquete.PesoKg, Paquete.ValorDeclarado));
}

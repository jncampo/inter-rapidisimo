using System.Text.RegularExpressions;
using InterRapidisimo.Domain.Comun;

namespace InterRapidisimo.Domain.Envios;

/// <summary>
/// Value object con los datos de un remitente o destinatario.
/// Se valida al construirse: un objeto Persona existente siempre es válido.
/// </summary>
public sealed record Persona
{
    private static readonly Regex RxLetras = new(Patrones.SoloLetras, RegexOptions.Compiled);
    private static readonly Regex RxTelefono = new(Patrones.Telefono, RegexOptions.Compiled);
    private static readonly Regex RxDireccion = new(Patrones.Direccion, RegexOptions.Compiled);
    private static readonly Regex RxDane = new(Patrones.CodigoDane, RegexOptions.Compiled);

    public const int LongitudMaximaNombre = 50;
    public const int LongitudMaximaDireccion = 150;

    private Persona() { }

    public required TipoDocumento TipoDocumento { get; init; }
    public required string NumeroDocumento { get; init; }
    public required string PrimerNombre { get; init; }
    public string? SegundoNombre { get; init; }
    public required string PrimerApellido { get; init; }
    public string? SegundoApellido { get; init; }
    public required string CiudadDane { get; init; }
    public required string Direccion { get; init; }
    public required string Telefono { get; init; }

    public string NombreCompleto =>
        string.Join(' ', new[] { PrimerNombre, SegundoNombre, PrimerApellido, SegundoApellido }
            .Where(p => !string.IsNullOrWhiteSpace(p)));

    /// <param name="rol">"remitente" o "destinatario"; se usa para identificar el campo con error.</param>
    public static Persona Crear(
        string rol,
        string? tipoDocumento,
        string? numeroDocumento,
        string? primerNombre,
        string? segundoNombre,
        string? primerApellido,
        string? segundoApellido,
        string? ciudadDane,
        string? direccion,
        string? telefono)
    {
        var tipo = TipoDocumento.Desde(tipoDocumento, $"{rol}.tipoDocumento");

        var numero = Obligatorio(numeroDocumento, $"{rol}.numeroDocumento", "El número de documento");
        if (!tipo.EsNumeroValido(numero))
            throw new DatoInvalidoException($"{rol}.numeroDocumento",
                $"El número de documento para {tipo.Nombre} debe ser {tipo.DescripcionFormato}.");

        var direccionValida = Obligatorio(direccion, $"{rol}.direccion", "La dirección");
        if (direccionValida.Length > LongitudMaximaDireccion || !RxDireccion.IsMatch(direccionValida))
            throw new DatoInvalidoException($"{rol}.direccion",
                "La dirección solo admite letras, números, espacios y los caracteres # - . , ° (máx. 150).");

        var telefonoValido = Obligatorio(telefono, $"{rol}.telefono", "El teléfono");
        if (!RxTelefono.IsMatch(telefonoValido))
            throw new DatoInvalidoException($"{rol}.telefono", "El teléfono debe tener entre 7 y 10 dígitos, sin letras ni espacios.");

        var dane = Obligatorio(ciudadDane, $"{rol}.ciudadDane", "La ciudad");
        if (!RxDane.IsMatch(dane))
            throw new DatoInvalidoException($"{rol}.ciudadDane", "La ciudad seleccionada no es válida.");

        return new Persona
        {
            TipoDocumento = tipo,
            NumeroDocumento = numero.ToUpperInvariant(),
            PrimerNombre = NombreObligatorio(primerNombre, $"{rol}.primerNombre", "El primer nombre"),
            SegundoNombre = NombreOpcional(segundoNombre, $"{rol}.segundoNombre", "El segundo nombre"),
            PrimerApellido = NombreObligatorio(primerApellido, $"{rol}.primerApellido", "El primer apellido"),
            SegundoApellido = NombreOpcional(segundoApellido, $"{rol}.segundoApellido", "El segundo apellido"),
            CiudadDane = dane,
            Direccion = direccionValida,
            Telefono = telefonoValido
        };
    }

    private static string Obligatorio(string? valor, string campo, string etiqueta)
    {
        var limpio = valor?.Trim();
        if (string.IsNullOrEmpty(limpio))
            throw new DatoInvalidoException(campo, $"{etiqueta} es obligatorio.");
        return limpio;
    }

    private static string NombreObligatorio(string? valor, string campo, string etiqueta)
    {
        var limpio = Obligatorio(valor, campo, etiqueta);
        ValidarLetras(limpio, campo, etiqueta);
        return limpio;
    }

    private static string? NombreOpcional(string? valor, string campo, string etiqueta)
    {
        var limpio = valor?.Trim();
        if (string.IsNullOrEmpty(limpio)) return null;
        ValidarLetras(limpio, campo, etiqueta);
        return limpio;
    }

    private static void ValidarLetras(string valor, string campo, string etiqueta)
    {
        if (valor.Length > LongitudMaximaNombre || !RxLetras.IsMatch(valor))
            throw new DatoInvalidoException(campo, $"{etiqueta} solo admite letras (con tildes y ñ), sin números ni símbolos (máx. {LongitudMaximaNombre}).");
    }
}

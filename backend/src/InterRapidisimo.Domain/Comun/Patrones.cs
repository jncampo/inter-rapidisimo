namespace InterRapidisimo.Domain.Comun;

/// <summary>
/// Expresiones regulares de validación de entradas. Son constantes para poder reutilizarlas
/// tanto en el dominio como en los atributos de los contratos HTTP (validación en servidor).
/// </summary>
public static class Patrones
{
    /// <summary>Solo letras (incluye tildes, diéresis y ñ). Permite palabras separadas por un espacio (ej. "De la Hoz").</summary>
    public const string SoloLetras = @"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ]+(?: [A-Za-zÁÉÍÓÚÜÑáéíóúüñ]+)*$";

    /// <summary>Solo dígitos.</summary>
    public const string SoloNumeros = @"^[0-9]+$";

    /// <summary>Teléfono colombiano: 7 a 10 dígitos, sin espacios ni letras.</summary>
    public const string Telefono = @"^[0-9]{7,10}$";

    /// <summary>Dirección: alfanumérico más los caracteres propios de una dirección (# - . , °).</summary>
    public const string Direccion = @"^[A-Za-z0-9ÁÉÍÓÚÜÑáéíóúüñ#\-.,° ]+$";

    /// <summary>Código DANE del municipio (5 dígitos).</summary>
    public const string CodigoDane = @"^[0-9]{5}$";

    /// <summary>Número de documento: alfanumérico (la regla fina depende del tipo).</summary>
    public const string NumeroDocumento = @"^[A-Za-z0-9]+$";
}

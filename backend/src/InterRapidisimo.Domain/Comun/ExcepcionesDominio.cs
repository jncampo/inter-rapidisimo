namespace InterRapidisimo.Domain.Comun;

/// <summary>Base de las excepciones controladas del dominio. El adaptador HTTP las traduce a ProblemDetails.</summary>
public abstract class DomainException(string codigo, string mensaje) : Exception(mensaje)
{
    /// <summary>Código estable y legible por máquina (lo consume el frontend).</summary>
    public string Codigo { get; } = codigo;
}

/// <summary>Un dato de entrada no cumple el formato o las restricciones básicas (HTTP 400).</summary>
public sealed class DatoInvalidoException(string campo, string mensaje)
    : DomainException("DATO_INVALIDO", mensaje)
{
    public string Campo { get; } = campo;
}

/// <summary>La operación viola una regla de negocio (HTTP 422): tope de valor declarado, límite volumétrico, etc.</summary>
public sealed class ReglaNegocioException(string codigo, string mensaje)
    : DomainException(codigo, mensaje);

/// <summary>El recurso solicitado no existe (HTTP 404).</summary>
public sealed class RecursoNoEncontradoException(string mensaje)
    : DomainException("NO_ENCONTRADO", mensaje);

/// <summary>Los parámetros de negocio guardados en BD son incoherentes o faltan (HTTP 500).</summary>
public sealed class ConfiguracionInvalidaException(string mensaje)
    : DomainException("CONFIGURACION_INVALIDA", mensaje);

public static class CodigosError
{
    public const string ValorDeclaradoExcedido = "VALOR_DECLARADO_EXCEDIDO";
    public const string VolumenExcedido = "VOLUMEN_EXCEDIDO";
    public const string SinRangoRecargo = "SIN_RANGO_RECARGO";
}

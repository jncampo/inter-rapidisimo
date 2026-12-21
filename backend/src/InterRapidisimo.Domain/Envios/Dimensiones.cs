using InterRapidisimo.Domain.Comun;

namespace InterRapidisimo.Domain.Envios;

/// <summary>Dimensiones del paquete en metros. El volumen se calcula, nunca se recibe del cliente.</summary>
public sealed record Dimensiones
{
    private Dimensiones(decimal largoM, decimal anchoM, decimal altoM)
    {
        LargoM = largoM;
        AnchoM = anchoM;
        AltoM = altoM;
    }

    public decimal LargoM { get; }
    public decimal AnchoM { get; }
    public decimal AltoM { get; }

    /// <summary>Volumen en m³ (redondeado a 6 decimales).</summary>
    public decimal VolumenM3 => Math.Round(LargoM * AnchoM * AltoM, 6, MidpointRounding.AwayFromZero);

    public static Dimensiones Crear(decimal largoM, decimal anchoM, decimal altoM)
    {
        Positivo(largoM, "paquete.largoM", "El largo");
        Positivo(anchoM, "paquete.anchoM", "El ancho");
        Positivo(altoM, "paquete.altoM", "El alto");
        return new Dimensiones(largoM, anchoM, altoM);
    }

    private static void Positivo(decimal valor, string campo, string etiqueta)
    {
        if (valor <= 0)
            throw new DatoInvalidoException(campo, $"{etiqueta} debe ser mayor que 0.");
    }
}

using InterRapidisimo.Domain.Tarifas;

namespace InterRapidisimo.Domain.Envios;

/// <summary>
/// Agregado raíz: venta de un envío (remesa). Solo puede crearse a través de <see cref="Registrar"/>,
/// que aplica todas las reglas de admisión y liquidación con los parámetros vigentes.
/// </summary>
public sealed class Envio
{
    private Envio(
        Persona remitente,
        Persona destinatario,
        Dimensiones dimensiones,
        decimal pesoKg,
        decimal valorDeclarado,
        Liquidacion liquidacion,
        int usuarioId,
        DateTime fechaCreacionUtc)
    {
        Remitente = remitente;
        Destinatario = destinatario;
        Dimensiones = dimensiones;
        PesoKg = pesoKg;
        ValorDeclarado = valorDeclarado;
        Liquidacion = liquidacion;
        UsuarioId = usuarioId;
        FechaCreacionUtc = fechaCreacionUtc;
    }

    /// <summary>Consecutivo asignado por la base de datos al persistir (0 mientras no se haya guardado).</summary>
    public long NumeroRemesa { get; private set; }

    /// <summary>Titular de la factura (regla de negocio: siempre el remitente).</summary>
    public Persona Remitente { get; }
    public Persona Destinatario { get; }
    public Dimensiones Dimensiones { get; }
    public decimal PesoKg { get; }
    public decimal ValorDeclarado { get; }
    public Liquidacion Liquidacion { get; }
    public int UsuarioId { get; }
    public DateTime FechaCreacionUtc { get; }

    public static Envio Registrar(
        Persona remitente,
        Persona destinatario,
        Dimensiones dimensiones,
        decimal pesoKg,
        decimal valorDeclarado,
        ParametrosTarifa parametros,
        int usuarioId,
        DateTime fechaCreacionUtc)
    {
        ArgumentNullException.ThrowIfNull(remitente);
        ArgumentNullException.ThrowIfNull(destinatario);
        ArgumentNullException.ThrowIfNull(dimensiones);
        ArgumentNullException.ThrowIfNull(parametros);

        // Cero confianza en el cliente: la liquidación siempre se recalcula aquí.
        var liquidacion = CalculadoraTarifa.Liquidar(pesoKg, valorDeclarado, dimensiones, parametros);

        return new Envio(remitente, destinatario, dimensiones, pesoKg, valorDeclarado, liquidacion, usuarioId, fechaCreacionUtc);
    }

    public void AsignarNumeroRemesa(long numeroRemesa)
    {
        if (NumeroRemesa != 0)
            throw new InvalidOperationException("El envío ya tiene número de remesa asignado.");
        if (numeroRemesa <= 0)
            throw new ArgumentOutOfRangeException(nameof(numeroRemesa));
        NumeroRemesa = numeroRemesa;
    }
}

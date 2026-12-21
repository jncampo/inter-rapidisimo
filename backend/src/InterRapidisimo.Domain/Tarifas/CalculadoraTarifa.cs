using InterRapidisimo.Domain.Comun;
using InterRapidisimo.Domain.Envios;

namespace InterRapidisimo.Domain.Tarifas;

/// <summary>
/// Servicio de dominio puro (sin estado ni dependencias) con las reglas de admisión y liquidación.
/// </summary>
public static class CalculadoraTarifa
{
    public static Liquidacion Liquidar(decimal pesoKg, decimal valorDeclarado, Dimensiones dimensiones, ParametrosTarifa parametros)
    {
        ArgumentNullException.ThrowIfNull(dimensiones);
        ArgumentNullException.ThrowIfNull(parametros);

        if (pesoKg <= 0)
            throw new DatoInvalidoException("paquete.pesoKg", "El peso debe ser mayor que 0.");
        if (valorDeclarado <= 0)
            throw new DatoInvalidoException("paquete.valorDeclarado", "El valor declarado debe ser mayor que 0.");

        ValidarAdmision(valorDeclarado, dimensiones, parametros);

        var valorBruto = CalcularValorBruto(pesoKg, parametros);
        var rango = ObtenerRango(valorDeclarado, parametros);
        var cargo = Redondear(valorBruto * rango.Porcentaje / 100m);
        var subtotal = valorBruto + cargo;
        var iva = Redondear(subtotal * parametros.PorcentajeIva / 100m);

        return new Liquidacion(valorBruto, rango.Porcentaje, cargo, subtotal, parametros.PorcentajeIva, iva, subtotal + iva);
    }

    /// <summary>Bloqueos de venta: tope de valor declarado y límite volumétrico (HTTP 422).</summary>
    public static void ValidarAdmision(decimal valorDeclarado, Dimensiones dimensiones, ParametrosTarifa parametros)
    {
        if (valorDeclarado > parametros.TopeValorDeclarado)
            throw new ReglaNegocioException(CodigosError.ValorDeclaradoExcedido,
                $"Venta bloqueada: el valor declarado ({valorDeclarado:N0}) supera el tope permitido ({parametros.TopeValorDeclarado:N0}).");

        if (dimensiones.VolumenM3 > parametros.VolumenMaximoM3)
            throw new ReglaNegocioException(CodigosError.VolumenExcedido,
                $"Venta bloqueada: el volumen ({dimensiones.VolumenM3:0.###} m³) supera el límite permitido ({parametros.VolumenMaximoM3:0.###} m³).");
    }

    /// <summary>
    /// Hasta el peso base se cobra la tarifa base. Por encima, cada kilo adicional se cobra completo:
    /// la fracción se redondea al kilo siguiente (ej. 5,2 kg ⇒ 1 kg adicional), práctica estándar en mensajería.
    /// </summary>
    public static decimal CalcularValorBruto(decimal pesoKg, ParametrosTarifa parametros)
    {
        if (pesoKg <= parametros.PesoBaseKg)
            return parametros.TarifaBase;

        var kilosAdicionales = Math.Ceiling(pesoKg - parametros.PesoBaseKg);
        return parametros.TarifaBase + kilosAdicionales * parametros.ValorKgAdicional;
    }

    private static RangoRecargo ObtenerRango(decimal valorDeclarado, ParametrosTarifa parametros) =>
        parametros.Rangos.FirstOrDefault(r => r.Contiene(valorDeclarado))
        ?? throw new ReglaNegocioException(CodigosError.SinRangoRecargo,
            $"No existe un rango de recargo configurado para el valor declarado {valorDeclarado:N0}.");

    private static decimal Redondear(decimal valor) => Math.Round(valor, 2, MidpointRounding.AwayFromZero);
}

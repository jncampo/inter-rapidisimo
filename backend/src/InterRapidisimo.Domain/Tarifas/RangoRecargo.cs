namespace InterRapidisimo.Domain.Tarifas;

/// <summary>Tramo de recargo por valor declarado. Intervalo (ValorDesde, ValorHasta]: abierto a la izquierda, cerrado a la derecha.</summary>
public sealed record RangoRecargo(string Codigo, decimal ValorDesde, decimal ValorHasta, decimal Porcentaje)
{
    public bool Contiene(decimal valorDeclarado) => valorDeclarado > ValorDesde && valorDeclarado <= ValorHasta;
}

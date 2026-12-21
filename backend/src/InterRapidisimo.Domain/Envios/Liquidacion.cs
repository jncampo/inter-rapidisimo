namespace InterRapidisimo.Domain.Envios;

/// <summary>Resultado inmutable de liquidar un envío. Los porcentajes quedan congelados en la venta.</summary>
public sealed record Liquidacion(
    decimal ValorBruto,
    decimal PorcentajeRecargo,
    decimal CargoValorDeclarado,
    decimal Subtotal,
    decimal PorcentajeIva,
    decimal ValorIva,
    decimal Total);

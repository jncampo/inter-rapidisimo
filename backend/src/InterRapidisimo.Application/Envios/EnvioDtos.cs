namespace InterRapidisimo.Application.Envios;

public sealed record PersonaComando(
    string TipoDocumento,
    string NumeroDocumento,
    string PrimerNombre,
    string? SegundoNombre,
    string PrimerApellido,
    string? SegundoApellido,
    string CiudadDane,
    string Direccion,
    string Telefono);

public sealed record PaqueteComando(decimal LargoM, decimal AnchoM, decimal AltoM, decimal PesoKg, decimal ValorDeclarado);

public sealed record RegistrarEnvioComando(PersonaComando Remitente, PersonaComando Destinatario, PaqueteComando Paquete);

// ---------- Modelo de lectura (remesa, factura y reporte) ----------

public sealed record PersonaDto(
    string TipoDocumento,
    string NumeroDocumento,
    string PrimerNombre,
    string? SegundoNombre,
    string PrimerApellido,
    string? SegundoApellido,
    string NombreCompleto,
    string CiudadDane,
    string CiudadNombre,
    string Departamento,
    string Direccion,
    string Telefono);

public sealed record PaqueteDto(decimal LargoM, decimal AnchoM, decimal AltoM, decimal VolumenM3, decimal PesoKg, decimal ValorDeclarado);

public sealed record LiquidacionDto(
    decimal ValorBruto,
    decimal PorcentajeRecargo,
    decimal CargoValorDeclarado,
    decimal Subtotal,
    decimal PorcentajeIva,
    decimal ValorIva,
    decimal Total);

/// <summary>Detalle completo de una venta. La factura siempre se emite a nombre del <see cref="Remitente"/>.</summary>
public sealed record EnvioDetalleDto(
    long NumeroRemesa,
    DateTime FechaCreacionUtc,
    PersonaDto Remitente,
    PersonaDto Destinatario,
    PaqueteDto Paquete,
    LiquidacionDto Liquidacion);

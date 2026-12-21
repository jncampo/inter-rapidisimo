namespace InterRapidisimo.Infrastructure.Persistencia.Registros;

// Modelos de persistencia (tablas). Están separados del dominio a propósito:
// el dominio no conoce EF Core y los repositorios traducen entre ambos mundos.

public sealed class UsuarioRegistro
{
    public int Id { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
    public DateTime FechaCreacion { get; set; }
}

public sealed class ParametroNegocioRegistro
{
    public string Codigo { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public DateTime FechaActualizacion { get; set; }
}

public sealed class RangoValorDeclaradoRegistro
{
    public string Codigo { get; set; } = string.Empty;
    public decimal ValorDesde { get; set; }
    public decimal ValorHasta { get; set; }
    public decimal Porcentaje { get; set; }
    public int Orden { get; set; }
}

public sealed class TipoDocumentoRegistro
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
}

public sealed class CiudadRegistro
{
    public string CodigoDane { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Departamento { get; set; } = string.Empty;
    public bool Activa { get; set; } = true;
}

public sealed class EnvioRegistro
{
    public long Id { get; set; }
    public long NumeroRemesa { get; set; }

    public string RemitenteTipoDocumento { get; set; } = string.Empty;
    public string RemitenteNumeroDocumento { get; set; } = string.Empty;
    public string RemitentePrimerNombre { get; set; } = string.Empty;
    public string? RemitenteSegundoNombre { get; set; }
    public string RemitentePrimerApellido { get; set; } = string.Empty;
    public string? RemitenteSegundoApellido { get; set; }
    public string RemitenteCiudadDane { get; set; } = string.Empty;
    public string RemitenteDireccion { get; set; } = string.Empty;
    public string RemitenteTelefono { get; set; } = string.Empty;

    public string DestinatarioTipoDocumento { get; set; } = string.Empty;
    public string DestinatarioNumeroDocumento { get; set; } = string.Empty;
    public string DestinatarioPrimerNombre { get; set; } = string.Empty;
    public string? DestinatarioSegundoNombre { get; set; }
    public string DestinatarioPrimerApellido { get; set; } = string.Empty;
    public string? DestinatarioSegundoApellido { get; set; }
    public string DestinatarioCiudadDane { get; set; } = string.Empty;
    public string DestinatarioDireccion { get; set; } = string.Empty;
    public string DestinatarioTelefono { get; set; } = string.Empty;

    public decimal LargoM { get; set; }
    public decimal AnchoM { get; set; }
    public decimal AltoM { get; set; }
    public decimal VolumenM3 { get; set; }
    public decimal PesoKg { get; set; }
    public decimal ValorDeclarado { get; set; }

    public decimal ValorBruto { get; set; }
    public decimal PorcentajeRecargo { get; set; }
    public decimal CargoValorDeclarado { get; set; }
    public decimal Subtotal { get; set; }
    public decimal PorcentajeIva { get; set; }
    public decimal ValorIva { get; set; }
    public decimal Total { get; set; }

    public int UsuarioId { get; set; }
    public DateTime FechaCreacion { get; set; }
}

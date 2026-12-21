using InterRapidisimo.Api.Contratos;
using InterRapidisimo.Application.Envios;

namespace InterRapidisimo.Api.Tests;

/// <summary>Datos de prueba reutilizables (Ejemplo 2 del enunciado).</summary>
internal static class DatosPrueba
{
    public static EnvioDetalleDto Envio(long numeroRemesa = 1_000_001) => new(
        numeroRemesa,
        new DateTime(2026, 12, 21, 4, 6, 21, DateTimeKind.Utc),
        Persona("CC", "1020304050", "María", "Peña", "11001", "Bogotá D.C.", "Bogotá D.C."),
        Persona("CC", "80123456", "Carlos", "Rodríguez", "05001", "Medellín", "Antioquia"),
        new PaqueteDto(0.5m, 0.5m, 0.4m, 0.1m, 8m, 600_000m),
        new LiquidacionDto(51_000m, 2.5m, 1_275m, 52_275m, 19m, 9_932.25m, 62_207.25m));

    public static RegistrarEnvioSolicitud Solicitud() => new()
    {
        Remitente = new PersonaSolicitud
        {
            TipoDocumento = "CC", NumeroDocumento = "1020304050", PrimerNombre = "María", PrimerApellido = "Peña",
            CiudadDane = "11001", Direccion = "Cra 7 # 45-10", Telefono = "3001234567"
        },
        Destinatario = new PersonaSolicitud
        {
            TipoDocumento = "CC", NumeroDocumento = "80123456", PrimerNombre = "Carlos", SegundoNombre = "Andrés",
            PrimerApellido = "Rodríguez", CiudadDane = "05001", Direccion = "Calle 10 # 43A-20", Telefono = "6045551234"
        },
        Paquete = new PaqueteSolicitud { LargoM = 0.5m, AnchoM = 0.5m, AltoM = 0.4m, PesoKg = 8m, ValorDeclarado = 600_000m }
    };

    private static PersonaDto Persona(string tipo, string numero, string nombre, string apellido, string dane, string ciudad, string departamento) =>
        new(tipo, numero, nombre, null, apellido, null, $"{nombre} {apellido}", dane, ciudad, departamento, "Dirección de prueba", "3000000000");
}

using InterRapidisimo.Application.Envios;
using InterRapidisimo.Application.Puertos;
using InterRapidisimo.Domain.Envios;
using InterRapidisimo.Infrastructure.Persistencia.Registros;
using Microsoft.EntityFrameworkCore;

namespace InterRapidisimo.Infrastructure.Persistencia.Repositorios;

/// <summary>Adaptador de salida para el agregado Envio (escritura) y su modelo de lectura (remesa, factura, reporte).</summary>
internal sealed class EnvioRepositorio(InterRapidisimoDbContext db) : IEnvioRepositorio
{
    public async Task<long> RegistrarAsync(Envio envio, CancellationToken ct)
    {
        var registro = new EnvioRegistro
        {
            RemitenteTipoDocumento = envio.Remitente.TipoDocumento.Codigo,
            RemitenteNumeroDocumento = envio.Remitente.NumeroDocumento,
            RemitentePrimerNombre = envio.Remitente.PrimerNombre,
            RemitenteSegundoNombre = envio.Remitente.SegundoNombre,
            RemitentePrimerApellido = envio.Remitente.PrimerApellido,
            RemitenteSegundoApellido = envio.Remitente.SegundoApellido,
            RemitenteCiudadDane = envio.Remitente.CiudadDane,
            RemitenteDireccion = envio.Remitente.Direccion,
            RemitenteTelefono = envio.Remitente.Telefono,

            DestinatarioTipoDocumento = envio.Destinatario.TipoDocumento.Codigo,
            DestinatarioNumeroDocumento = envio.Destinatario.NumeroDocumento,
            DestinatarioPrimerNombre = envio.Destinatario.PrimerNombre,
            DestinatarioSegundoNombre = envio.Destinatario.SegundoNombre,
            DestinatarioPrimerApellido = envio.Destinatario.PrimerApellido,
            DestinatarioSegundoApellido = envio.Destinatario.SegundoApellido,
            DestinatarioCiudadDane = envio.Destinatario.CiudadDane,
            DestinatarioDireccion = envio.Destinatario.Direccion,
            DestinatarioTelefono = envio.Destinatario.Telefono,

            LargoM = envio.Dimensiones.LargoM,
            AnchoM = envio.Dimensiones.AnchoM,
            AltoM = envio.Dimensiones.AltoM,
            VolumenM3 = envio.Dimensiones.VolumenM3,
            PesoKg = envio.PesoKg,
            ValorDeclarado = envio.ValorDeclarado,

            ValorBruto = envio.Liquidacion.ValorBruto,
            PorcentajeRecargo = envio.Liquidacion.PorcentajeRecargo,
            CargoValorDeclarado = envio.Liquidacion.CargoValorDeclarado,
            Subtotal = envio.Liquidacion.Subtotal,
            PorcentajeIva = envio.Liquidacion.PorcentajeIva,
            ValorIva = envio.Liquidacion.ValorIva,
            Total = envio.Liquidacion.Total,

            UsuarioId = envio.UsuarioId,
            FechaCreacion = envio.FechaCreacionUtc
        };

        db.Envios.Add(registro);
        await db.SaveChangesAsync(ct);

        return registro.NumeroRemesa; // poblado por EF desde la secuencia de SQL Server
    }

    public async Task<EnvioDetalleDto?> ObtenerDetalleAsync(long numeroRemesa, CancellationToken ct) =>
        (await ConsultarAsync(db.Envios.Where(e => e.NumeroRemesa == numeroRemesa), ct)).FirstOrDefault();

    public async Task<IReadOnlyList<EnvioDetalleDto>> ListarAsync(CancellationToken ct) =>
        await ConsultarAsync(db.Envios, ct);

    private async Task<List<EnvioDetalleDto>> ConsultarAsync(IQueryable<EnvioRegistro> envios, CancellationToken ct)
    {
        var filas = await (
            from e in envios.AsNoTracking()
            join co in db.Ciudades on e.RemitenteCiudadDane equals co.CodigoDane
            join cd in db.Ciudades on e.DestinatarioCiudadDane equals cd.CodigoDane
            orderby e.NumeroRemesa descending
            select new { Envio = e, Origen = co, Destino = cd }
        ).ToListAsync(ct);

        return filas.Select(f => Mapear(f.Envio, f.Origen, f.Destino)).ToList();
    }

    private static EnvioDetalleDto Mapear(EnvioRegistro e, CiudadRegistro origen, CiudadRegistro destino) => new(
        e.NumeroRemesa,
        DateTime.SpecifyKind(e.FechaCreacion, DateTimeKind.Utc),
        new PersonaDto(
            e.RemitenteTipoDocumento, e.RemitenteNumeroDocumento,
            e.RemitentePrimerNombre, e.RemitenteSegundoNombre, e.RemitentePrimerApellido, e.RemitenteSegundoApellido,
            NombreCompleto(e.RemitentePrimerNombre, e.RemitenteSegundoNombre, e.RemitentePrimerApellido, e.RemitenteSegundoApellido),
            origen.CodigoDane, origen.Nombre, origen.Departamento, e.RemitenteDireccion, e.RemitenteTelefono),
        new PersonaDto(
            e.DestinatarioTipoDocumento, e.DestinatarioNumeroDocumento,
            e.DestinatarioPrimerNombre, e.DestinatarioSegundoNombre, e.DestinatarioPrimerApellido, e.DestinatarioSegundoApellido,
            NombreCompleto(e.DestinatarioPrimerNombre, e.DestinatarioSegundoNombre, e.DestinatarioPrimerApellido, e.DestinatarioSegundoApellido),
            destino.CodigoDane, destino.Nombre, destino.Departamento, e.DestinatarioDireccion, e.DestinatarioTelefono),
        new PaqueteDto(e.LargoM, e.AnchoM, e.AltoM, e.VolumenM3, e.PesoKg, e.ValorDeclarado),
        new LiquidacionDto(e.ValorBruto, e.PorcentajeRecargo, e.CargoValorDeclarado, e.Subtotal, e.PorcentajeIva, e.ValorIva, e.Total));

    private static string NombreCompleto(params string?[] partes) =>
        string.Join(' ', partes.Where(p => !string.IsNullOrWhiteSpace(p)));
}

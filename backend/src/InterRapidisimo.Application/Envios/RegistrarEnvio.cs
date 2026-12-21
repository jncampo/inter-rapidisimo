using InterRapidisimo.Application.Puertos;
using InterRapidisimo.Domain.Comun;
using InterRapidisimo.Domain.Envios;

namespace InterRapidisimo.Application.Envios;

/// <summary>Puerto de entrada (caso de uso) HU-02/HU-03/HU-04.</summary>
public interface IRegistrarEnvio
{
    Task<EnvioDetalleDto> EjecutarAsync(RegistrarEnvioComando comando, CancellationToken ct);
}

internal sealed class RegistrarEnvio(
    IParametrosTarifaRepositorio parametrosRepositorio,
    ICatalogoRepositorio catalogo,
    IEnvioRepositorio envios,
    IUsuarioActual usuarioActual,
    TimeProvider reloj) : IRegistrarEnvio
{
    public async Task<EnvioDetalleDto> EjecutarAsync(RegistrarEnvioComando comando, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(comando);

        var remitente = CrearPersona("remitente", comando.Remitente);
        var destinatario = CrearPersona("destinatario", comando.Destinatario);
        var dimensiones = Dimensiones.Crear(comando.Paquete.LargoM, comando.Paquete.AnchoM, comando.Paquete.AltoM);

        await ValidarCiudadAsync(remitente.CiudadDane, "remitente.ciudadDane", ct);
        await ValidarCiudadAsync(destinatario.CiudadDane, "destinatario.ciudadDane", ct);

        // Parámetros siempre frescos desde BD: un cambio hecho por el evaluador aplica en la siguiente venta.
        var parametros = await parametrosRepositorio.ObtenerVigentesAsync(ct);

        var envio = Envio.Registrar(
            remitente,
            destinatario,
            dimensiones,
            comando.Paquete.PesoKg,
            comando.Paquete.ValorDeclarado,
            parametros,
            usuarioActual.Id,
            reloj.GetUtcNow().UtcDateTime);

        var numeroRemesa = await envios.RegistrarAsync(envio, ct);
        envio.AsignarNumeroRemesa(numeroRemesa);

        return await envios.ObtenerDetalleAsync(numeroRemesa, ct)
               ?? throw new InvalidOperationException($"No se pudo leer la remesa {numeroRemesa} recién registrada.");
    }

    private static Persona CrearPersona(string rol, PersonaComando? p)
    {
        if (p is null)
            throw new DatoInvalidoException(rol, $"Los datos del {rol} son obligatorios.");

        return Persona.Crear(rol, p.TipoDocumento, p.NumeroDocumento, p.PrimerNombre, p.SegundoNombre,
            p.PrimerApellido, p.SegundoApellido, p.CiudadDane, p.Direccion, p.Telefono);
    }

    private async Task ValidarCiudadAsync(string codigoDane, string campo, CancellationToken ct)
    {
        if (!await catalogo.ExisteCiudadAsync(codigoDane, ct))
            throw new DatoInvalidoException(campo, "La ciudad seleccionada no existe en el catálogo.");
    }
}

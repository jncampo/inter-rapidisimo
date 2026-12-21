using InterRapidisimo.Application.Comun;
using InterRapidisimo.Application.Puertos;

namespace InterRapidisimo.Application.Autenticacion;

public sealed record LoginComando(string NombreUsuario, string Contrasena);

public sealed record UsuarioAutenticadoDto(string NombreUsuario, string NombreCompleto, string Rol);

public sealed record LoginResultado(string Token, DateTime ExpiraUtc, UsuarioAutenticadoDto Usuario);

/// <summary>Puerto de entrada (caso de uso) HU-01.</summary>
public interface IAutenticarUsuario
{
    Task<LoginResultado> EjecutarAsync(LoginComando comando, CancellationToken ct);
}

internal sealed class AutenticarUsuario(
    IUsuarioRepositorio usuarios,
    IHashContrasena hash,
    IGeneradorToken generadorToken) : IAutenticarUsuario
{
    public async Task<LoginResultado> EjecutarAsync(LoginComando comando, CancellationToken ct)
    {
        var usuario = await usuarios.ObtenerPorNombreUsuarioAsync(comando.NombreUsuario.Trim(), ct);

        // Mismo error para "no existe", "inactivo" y "contraseña errada": no se revela cuál falló.
        if (usuario is null || !usuario.Activo || !hash.Verificar(comando.Contrasena, usuario.PasswordHash))
            throw new AutenticacionFallidaException();

        var token = generadorToken.Generar(usuario);
        return new LoginResultado(token.Token, token.ExpiraUtc,
            new UsuarioAutenticadoDto(usuario.NombreUsuario, usuario.NombreCompleto, usuario.Rol));
    }
}

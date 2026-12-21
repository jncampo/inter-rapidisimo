using InterRapidisimo.Application.Puertos;
using Microsoft.EntityFrameworkCore;

namespace InterRapidisimo.Infrastructure.Persistencia.Repositorios;

internal sealed class UsuarioRepositorio(InterRapidisimoDbContext db) : IUsuarioRepositorio
{
    public Task<UsuarioCredenciales?> ObtenerPorNombreUsuarioAsync(string nombreUsuario, CancellationToken ct) =>
        db.Usuarios.AsNoTracking()
            .Where(u => u.NombreUsuario == nombreUsuario)
            .Select(u => new UsuarioCredenciales(u.Id, u.NombreUsuario, u.NombreCompleto, u.Rol, u.PasswordHash, u.Activo))
            .FirstOrDefaultAsync(ct);
}

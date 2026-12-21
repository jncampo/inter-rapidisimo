using InterRapidisimo.Infrastructure.Persistencia.Registros;
using Microsoft.EntityFrameworkCore;

namespace InterRapidisimo.Infrastructure.Persistencia;

/// <summary>
/// Mapea las tablas definidas en el proyecto <c>database</c> (fuente oficial del esquema).
/// No se usan migraciones de EF: el esquema se publica desde el .dacpac.
/// </summary>
public sealed class InterRapidisimoDbContext(DbContextOptions<InterRapidisimoDbContext> options) : DbContext(options)
{
    public DbSet<UsuarioRegistro> Usuarios => Set<UsuarioRegistro>();
    public DbSet<ParametroNegocioRegistro> Parametros => Set<ParametroNegocioRegistro>();
    public DbSet<RangoValorDeclaradoRegistro> RangosValorDeclarado => Set<RangoValorDeclaradoRegistro>();
    public DbSet<TipoDocumentoRegistro> TiposDocumento => Set<TipoDocumentoRegistro>();
    public DbSet<CiudadRegistro> Ciudades => Set<CiudadRegistro>();
    public DbSet<EnvioRegistro> Envios => Set<EnvioRegistro>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("dbo");

        modelBuilder.Entity<UsuarioRegistro>(e =>
        {
            e.ToTable("Usuario");
            e.HasKey(x => x.Id);
            e.Property(x => x.NombreUsuario).HasMaxLength(50);
            e.Property(x => x.PasswordHash).HasMaxLength(256);
            e.Property(x => x.NombreCompleto).HasMaxLength(150);
            e.Property(x => x.Rol).HasMaxLength(30);
            e.HasIndex(x => x.NombreUsuario).IsUnique();
        });

        modelBuilder.Entity<ParametroNegocioRegistro>(e =>
        {
            e.ToTable("ParametroNegocio");
            e.HasKey(x => x.Codigo);
            e.Property(x => x.Codigo).HasMaxLength(50).IsUnicode(false);
            e.Property(x => x.Valor).HasPrecision(18, 4);
            e.Property(x => x.Descripcion).HasMaxLength(200);
        });

        modelBuilder.Entity<RangoValorDeclaradoRegistro>(e =>
        {
            e.ToTable("RangoValorDeclarado");
            e.HasKey(x => x.Codigo);
            e.Property(x => x.Codigo).HasMaxLength(30).IsUnicode(false);
            e.Property(x => x.ValorDesde).HasPrecision(18, 2);
            e.Property(x => x.ValorHasta).HasPrecision(18, 2);
            e.Property(x => x.Porcentaje).HasPrecision(9, 4);
        });

        modelBuilder.Entity<TipoDocumentoRegistro>(e =>
        {
            e.ToTable("TipoDocumento");
            e.HasKey(x => x.Codigo);
            e.Property(x => x.Codigo).HasMaxLength(5).IsUnicode(false);
            e.Property(x => x.Nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<CiudadRegistro>(e =>
        {
            e.ToTable("Ciudad");
            e.HasKey(x => x.CodigoDane);
            e.Property(x => x.CodigoDane).HasMaxLength(5).IsFixedLength().IsUnicode(false);
            e.Property(x => x.Nombre).HasMaxLength(100);
            e.Property(x => x.Departamento).HasMaxLength(100);
        });

        modelBuilder.Entity<EnvioRegistro>(e =>
        {
            e.ToTable("Envio");
            e.HasKey(x => x.Id);

            // El consecutivo lo asigna SQL Server con la secuencia (arranca en 1000001).
            // EF lo omite en el INSERT y lo recupera con OUTPUT INSERTED.
            e.Property(x => x.NumeroRemesa).HasDefaultValueSql("NEXT VALUE FOR [dbo].[SeqNumeroRemesa]");
            e.HasIndex(x => x.NumeroRemesa).IsUnique();

            foreach (var prefijo in new[] { "Remitente", "Destinatario" })
            {
                e.Property<string>($"{prefijo}TipoDocumento").HasMaxLength(5).IsUnicode(false);
                e.Property<string>($"{prefijo}NumeroDocumento").HasMaxLength(20).IsUnicode(false);
                e.Property<string>($"{prefijo}PrimerNombre").HasMaxLength(50);
                e.Property<string?>($"{prefijo}SegundoNombre").HasMaxLength(50);
                e.Property<string>($"{prefijo}PrimerApellido").HasMaxLength(50);
                e.Property<string?>($"{prefijo}SegundoApellido").HasMaxLength(50);
                e.Property<string>($"{prefijo}CiudadDane").HasMaxLength(5).IsFixedLength().IsUnicode(false);
                e.Property<string>($"{prefijo}Direccion").HasMaxLength(150);
                e.Property<string>($"{prefijo}Telefono").HasMaxLength(15).IsUnicode(false);
            }

            e.Property(x => x.LargoM).HasPrecision(9, 3);
            e.Property(x => x.AnchoM).HasPrecision(9, 3);
            e.Property(x => x.AltoM).HasPrecision(9, 3);
            e.Property(x => x.VolumenM3).HasPrecision(12, 6);
            e.Property(x => x.PesoKg).HasPrecision(9, 3);
            e.Property(x => x.ValorDeclarado).HasPrecision(18, 2);
            e.Property(x => x.ValorBruto).HasPrecision(18, 2);
            e.Property(x => x.PorcentajeRecargo).HasPrecision(9, 4);
            e.Property(x => x.CargoValorDeclarado).HasPrecision(18, 2);
            e.Property(x => x.Subtotal).HasPrecision(18, 2);
            e.Property(x => x.PorcentajeIva).HasPrecision(9, 4);
            e.Property(x => x.ValorIva).HasPrecision(18, 2);
            e.Property(x => x.Total).HasPrecision(18, 2);
        });
    }
}

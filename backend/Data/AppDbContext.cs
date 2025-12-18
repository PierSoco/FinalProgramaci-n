using Microsoft.EntityFrameworkCore;
using ParcialProgramacion.Api.Models;

namespace ParcialProgramacion.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Localidad> Localidades => Set<Localidad>();
    public DbSet<TipoDeCorte> TiposDeCorte => Set<TipoDeCorte>();
    public DbSet<VentaDeServicio> Ventas => Set<VentaDeServicio>();
    public DbSet<DetalleVentaDeServicio> Detalles => Set<DetalleVentaDeServicio>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Localidad>(entity =>
        {
            entity.ToTable("Localidades");
            entity.Property(l => l.LocalidadNombre)
                .HasColumnName("Localidad")
                .HasMaxLength(80)
                .IsRequired();
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.ToTable("Clientes");
            entity.Property(c => c.TipoDoc).HasMaxLength(3).IsRequired();
            entity.Property(c => c.Documento).HasMaxLength(11).IsRequired();
            entity.Property(c => c.Apellido).HasMaxLength(40).IsRequired();
            entity.Property(c => c.Nombre).HasMaxLength(40).IsRequired();
            entity.Property(c => c.Domicilio).HasMaxLength(80);
            entity.Property(c => c.TelefonoFijo).HasMaxLength(50);
            entity.Property(c => c.TelefonoCelular).HasMaxLength(50);
            entity.Property(c => c.Facebook).HasMaxLength(50);
            entity.Property(c => c.Twitter).HasMaxLength(50);
        });

        modelBuilder.Entity<TipoDeCorte>(entity =>
        {
            entity.ToTable("TipoDeCorte");
            entity.Property(t => t.Nombre).HasColumnName("TipoDeCorte").HasMaxLength(80).IsRequired();
            entity.Property(t => t.PrecioServicio).HasColumnType("money");
        });

        modelBuilder.Entity<VentaDeServicio>(entity =>
        {
            entity.ToTable("VentaDeServicios");
        });

        modelBuilder.Entity<DetalleVentaDeServicio>(entity =>
        {
            entity.ToTable("DetalleVentaDeServicio");
            entity.Property(d => d.Precio).HasColumnType("money");
        });
    }
}

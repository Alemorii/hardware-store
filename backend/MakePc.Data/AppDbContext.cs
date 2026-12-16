using MakePc.Entities;
using Microsoft.EntityFrameworkCore;

namespace MakePc.Data;

/// <summary>
/// Contexto principal de Entity Framework Core para la aplicación MakePc.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Marca> Marcas => Set<Marca>();
    public DbSet<Procesador> Procesadores => Set<Procesador>();
    public DbSet<Motherboard> Motherboards => Set<Motherboard>();
    public DbSet<MemoriaRam> MemoriasRam => Set<MemoriaRam>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.ToTable("Categorias");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Nombre)
                .IsRequired()
                .HasMaxLength(100);
            entity.HasIndex(c => c.Nombre)
                .IsUnique();
            entity.Property(c => c.MaxCantidad)
                .IsRequired()
                .HasDefaultValue(1);

            entity.HasData(
                new Categoria { Id = 1, Nombre = "Procesadores", OrdenPaso = 1, MaxCantidad = 1 },
                new Categoria { Id = 2, Nombre = "Placas de Video", OrdenPaso = 4, MaxCantidad = 1 },
                new Categoria { Id = 3, Nombre = "Memorias RAM", OrdenPaso = 3, MaxCantidad = 4 },
                new Categoria { Id = 4, Nombre = "Almacenamiento", OrdenPaso = 5, MaxCantidad = 4 },
                new Categoria { Id = 5, Nombre = "Motherboards", OrdenPaso = 2, MaxCantidad = 1 },
                new Categoria { Id = 6, Nombre = "Fuentes", OrdenPaso = 6, MaxCantidad = 1 },
                new Categoria { Id = 7, Nombre = "Gabinetes", OrdenPaso = 7, MaxCantidad = 1 },
                new Categoria { Id = 8, Nombre = "Periféricos", OrdenPaso = null, MaxCantidad = 1 }
            );
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.UseTptMappingStrategy();
            entity.ToTable("Productos");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Nombre)
                .IsRequired()
                .HasMaxLength(150);
            entity.Property(p => p.Modelo)
                .HasMaxLength(100);
            entity.Property(p => p.ImagenUrl)
                .HasMaxLength(500);
            entity.Property(p => p.Precio)
                .HasColumnType("numeric(18,2)");
            entity.Property(p => p.Cantidad)
                .IsRequired();

            entity.HasOne(p => p.Categoria)
                .WithMany(c => c.Productos)
                .HasForeignKey(p => p.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.Marca)
                .WithMany(m => m.Productos)
                .HasForeignKey(p => p.MarcaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Procesador>(entity =>
        {
            entity.ToTable("Procesadores");
            entity.Property(p => p.Socket)
                .HasConversion<string>()
                .HasMaxLength(30);
            entity.Property(p => p.FrecuenciaBaseGhz)
                .HasColumnType("numeric(4,2)");
            entity.Property(p => p.FrecuenciaBoostGhz)
                .HasColumnType("numeric(4,2)");
        });

        modelBuilder.Entity<Motherboard>(entity =>
        {
            entity.ToTable("Motherboards");
            entity.Property(m => m.Socket)
                .HasConversion<string>()
                .HasMaxLength(30);
            entity.Property(m => m.TipoMemoria)
                .HasConversion<string>()
                .HasMaxLength(30);
            entity.Property(m => m.FactorForma)
                .HasConversion<string>()
                .HasMaxLength(30);
            entity.Property(m => m.Chipset)
                .HasMaxLength(50);
        });

        modelBuilder.Entity<MemoriaRam>(entity =>
        {
            entity.ToTable("MemoriasRam");
            entity.Property(r => r.Tipo)
                .HasConversion<string>()
                .HasMaxLength(30);
        });

        modelBuilder.Entity<Marca>(entity =>
        {
            entity.ToTable("Marcas");
            entity.HasKey(m => m.Id);

            entity.Property(m => m.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasIndex(m => m.Nombre)
                .IsUnique();

            entity.HasData(
                new Marca { Id = 1, Nombre = "AMD" },
                new Marca { Id = 2, Nombre = "Intel" },
                new Marca { Id = 3, Nombre = "NVIDIA" },
                new Marca { Id = 4, Nombre = "ASUS" },
                new Marca { Id = 5, Nombre = "MSI" },
                new Marca { Id = 6, Nombre = "Gigabyte" },
                new Marca { Id = 7, Nombre = "Corsair" },
                new Marca { Id = 8, Nombre = "Kingston" },
                new Marca { Id = 9, Nombre = "Samsung" },
                new Marca { Id = 10, Nombre = "Western Digital" },
                new Marca { Id = 11, Nombre = "Cooler Master" },
                new Marca { Id = 12, Nombre = "Logitech" }
            );
        });
    }
}

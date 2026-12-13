using MakePc.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace MakePc.DAL.Data;

/// <summary>
/// Contexto principal de Entity Framework Core para la aplicación MakePc.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();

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

            entity.HasData(
                new Categoria { Id = 1, Nombre = "Procesadores" },
                new Categoria { Id = 2, Nombre = "Placas de Video" },
                new Categoria { Id = 3, Nombre = "Memorias RAM" },
                new Categoria { Id = 4, Nombre = "Almacenamiento" },
                new Categoria { Id = 5, Nombre = "Motherboards" },
                new Categoria { Id = 6, Nombre = "Fuentes" },
                new Categoria { Id = 7, Nombre = "Gabinetes" },
                new Categoria { Id = 8, Nombre = "Periféricos" }
            );
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.ToTable("Productos");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Nombre)
                .IsRequired()
                .HasMaxLength(150);
            entity.Property(p => p.Precio)
                .HasColumnType("decimal(18,2)");
            entity.Property(p => p.Cantidad)
                .IsRequired();

            entity.HasOne(p => p.Categoria)
                .WithMany(c => c.Productos)
                .HasForeignKey(p => p.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}

using MakePc.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MakePc.Data;

/// <summary>
/// Contexto principal de Entity Framework Core para la aplicación MakePc.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Marca> Marcas => Set<Marca>();
    public DbSet<Procesador> Procesadores => Set<Procesador>();
    public DbSet<Motherboard> Motherboards => Set<Motherboard>();
    public DbSet<MemoriaRam> MemoriasRam => Set<MemoriaRam>();
    public DbSet<PlacaDeVideo> PlacasDeVideo => Set<PlacaDeVideo>();
    public DbSet<Almacenamiento> Almacenamientos => Set<Almacenamiento>();
    public DbSet<Fuente> Fuentes => Set<Fuente>();
    public DbSet<Gabinete> Gabinetes => Set<Gabinete>();
    public DbSet<Armado> Armados => Set<Armado>();
    public DbSet<ArmadoProducto> ArmadosProductos => Set<ArmadoProducto>();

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

            entity.HasData(
                new Producto { Id = 22, Nombre = "Logitech G203 Lightsync", Modelo = "910-005790", Precio = 29.99m, Cantidad = 10, CategoriaId = 8, MarcaId = 12 },
                new Producto { Id = 23, Nombre = "Corsair HS80 RGB Wireless", Modelo = "CA-9011235-NA", Precio = 149.99m, Cantidad = 10, CategoriaId = 8, MarcaId = 7 },
                new Producto { Id = 24, Nombre = "Logitech G Pro X Superlight 2", Modelo = "910-006628", Precio = 159.99m, Cantidad = 10, CategoriaId = 8, MarcaId = 12 }
            );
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

            entity.HasData(
                new Procesador { Id = 1, Nombre = "AMD Ryzen 5 5600X", Modelo = "100-100000065BOX", Precio = 149.99m, Cantidad = 10, CategoriaId = 1, MarcaId = 1, Socket = TipoSocket.AM4, Nucleos = 6, Hilos = 12, FrecuenciaBaseGhz = 3.70m, FrecuenciaBoostGhz = 4.60m, TdpWatts = 65, GraficosIntegrados = false },
                new Procesador { Id = 2, Nombre = "AMD Ryzen 5 7600", Modelo = "100-100001015BOX", Precio = 219.99m, Cantidad = 10, CategoriaId = 1, MarcaId = 1, Socket = TipoSocket.AM5, Nucleos = 6, Hilos = 12, FrecuenciaBaseGhz = 3.80m, FrecuenciaBoostGhz = 5.10m, TdpWatts = 65, GraficosIntegrados = true },
                new Procesador { Id = 3, Nombre = "Intel Core i7-14700K", Modelo = "BX8071514700K", Precio = 399.99m, Cantidad = 10, CategoriaId = 1, MarcaId = 2, Socket = TipoSocket.LGA1700, Nucleos = 20, Hilos = 28, FrecuenciaBaseGhz = 3.40m, FrecuenciaBoostGhz = 5.60m, TdpWatts = 125, GraficosIntegrados = true }
            );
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

            entity.HasData(
                new Motherboard { Id = 4, Nombre = "MSI B550M PRO-VDH", Modelo = "B550M-PRO-VDH", Precio = 119.99m, Cantidad = 10, CategoriaId = 5, MarcaId = 5, Socket = TipoSocket.AM4, TipoMemoria = TipoMemoria.DDR4, FactorForma = FactorForma.MicroATX, SlotsRam = 4, MaxRamGb = 128, SlotsM2 = 2, Chipset = "B550" },
                new Motherboard { Id = 5, Nombre = "Gigabyte B760M DS3H", Modelo = "B760M-DS3H", Precio = 139.99m, Cantidad = 10, CategoriaId = 5, MarcaId = 6, Socket = TipoSocket.LGA1700, TipoMemoria = TipoMemoria.DDR5, FactorForma = FactorForma.MicroATX, SlotsRam = 4, MaxRamGb = 192, SlotsM2 = 2, Chipset = "B760" },
                new Motherboard { Id = 6, Nombre = "ASUS ROG STRIX B650E-F", Modelo = "ROG-STRIX-B650E-F", Precio = 259.99m, Cantidad = 10, CategoriaId = 5, MarcaId = 4, Socket = TipoSocket.AM5, TipoMemoria = TipoMemoria.DDR5, FactorForma = FactorForma.ATX, SlotsRam = 4, MaxRamGb = 128, SlotsM2 = 3, Chipset = "B650E" }
            );
        });

        modelBuilder.Entity<MemoriaRam>(entity =>
        {
            entity.ToTable("MemoriasRam");
            entity.Property(r => r.Tipo)
                .HasConversion<string>()
                .HasMaxLength(30);

            entity.HasData(
                new MemoriaRam { Id = 7, Nombre = "Corsair Vengeance LPX 16GB (2x8GB) DDR4", Modelo = "CMK16GX4M2B3200C16", Precio = 44.99m, Cantidad = 10, CategoriaId = 3, MarcaId = 7, Tipo = TipoMemoria.DDR4, CapacidadGb = 16, Modulos = 2, FrecuenciaMhz = 3200, LatenciaCl = 16 },
                new MemoriaRam { Id = 8, Nombre = "Kingston Fury Beast 16GB (1x16GB) DDR5", Modelo = "KF556C36BBE-16", Precio = 59.99m, Cantidad = 10, CategoriaId = 3, MarcaId = 8, Tipo = TipoMemoria.DDR5, CapacidadGb = 16, Modulos = 1, FrecuenciaMhz = 5600, LatenciaCl = 36 },
                new MemoriaRam { Id = 9, Nombre = "Corsair Vengeance 32GB (2x16GB) DDR5", Modelo = "CMK32GX5M2B6000C30", Precio = 114.99m, Cantidad = 10, CategoriaId = 3, MarcaId = 7, Tipo = TipoMemoria.DDR5, CapacidadGb = 32, Modulos = 2, FrecuenciaMhz = 6000, LatenciaCl = 30 }
            );
        });

        modelBuilder.Entity<PlacaDeVideo>(entity =>
        {
            entity.ToTable("PlacasDeVideo");
            entity.Property(g => g.Chipset)
                .HasMaxLength(50);

            entity.HasData(
                new PlacaDeVideo { Id = 10, Nombre = "MSI GeForce RTX 4060 Ventus 2X", Modelo = "RTX-4060-VENTUS-2X-8G", Precio = 299.99m, Cantidad = 10, CategoriaId = 2, MarcaId = 5, VramGb = 8, LongitudMm = 199, TdpWatts = 115, Chipset = "RTX 4060" },
                new PlacaDeVideo { Id = 11, Nombre = "ASUS Dual Radeon RX 7800 XT", Modelo = "DUAL-RX7800XT-O16G", Precio = 499.99m, Cantidad = 10, CategoriaId = 2, MarcaId = 4, VramGb = 16, LongitudMm = 280, TdpWatts = 263, Chipset = "RX 7800 XT" },
                new PlacaDeVideo { Id = 12, Nombre = "Gigabyte GeForce RTX 4080 SUPER Gaming OC", Modelo = "GV-N408SGAMING-OC-16GD", Precio = 1049.99m, Cantidad = 10, CategoriaId = 2, MarcaId = 6, VramGb = 16, LongitudMm = 342, TdpWatts = 320, Chipset = "RTX 4080 SUPER" }
            );
        });

        modelBuilder.Entity<Almacenamiento>(entity =>
        {
            entity.ToTable("Almacenamientos");
            entity.Property(a => a.Tipo)
                .HasConversion<string>()
                .HasMaxLength(30);

            entity.HasData(
                new Almacenamiento { Id = 13, Nombre = "WD Blue 1TB HDD", Modelo = "WD10EZEX", Precio = 49.99m, Cantidad = 10, CategoriaId = 4, MarcaId = 10, Tipo = TipoAlmacenamiento.Hdd, CapacidadGb = 1000, LecturaMbS = 150, EscrituraMbS = 150 },
                new Almacenamiento { Id = 14, Nombre = "Kingston A400 960GB SATA SSD", Modelo = "SA400S37/960G", Precio = 59.99m, Cantidad = 10, CategoriaId = 4, MarcaId = 8, Tipo = TipoAlmacenamiento.SataSsd, CapacidadGb = 960, LecturaMbS = 500, EscrituraMbS = 450 },
                new Almacenamiento { Id = 15, Nombre = "Samsung 990 PRO 2TB NVMe", Modelo = "MZ-V9P2T0B", Precio = 169.99m, Cantidad = 10, CategoriaId = 4, MarcaId = 9, Tipo = TipoAlmacenamiento.NVMe, CapacidadGb = 2000, LecturaMbS = 7450, EscrituraMbS = 6900 }
            );
        });

        modelBuilder.Entity<Fuente>(entity =>
        {
            entity.ToTable("Fuentes");
            entity.Property(f => f.Certificacion)
                .HasMaxLength(50);

            entity.HasData(
                new Fuente { Id = 16, Nombre = "Cooler Master MWE 550W Bronze", Modelo = "MPE-5501-ACAAB", Precio = 54.99m, Cantidad = 10, CategoriaId = 6, MarcaId = 11, PotenciaWatts = 550, Certificacion = "80 Plus Bronze", Modular = false },
                new Fuente { Id = 17, Nombre = "Corsair RM750e 750W Gold", Modelo = "CP-9020262", Precio = 99.99m, Cantidad = 10, CategoriaId = 6, MarcaId = 7, PotenciaWatts = 750, Certificacion = "80 Plus Gold", Modular = true },
                new Fuente { Id = 18, Nombre = "MSI MPG A1000G 1000W Gold", Modelo = "MPG-A1000G-PCIE5", Precio = 169.99m, Cantidad = 10, CategoriaId = 6, MarcaId = 5, PotenciaWatts = 1000, Certificacion = "80 Plus Gold", Modular = true }
            );
        });

        modelBuilder.Entity<Gabinete>(entity =>
        {
            entity.ToTable("Gabinetes");
            entity.Property(c => c.FactorFormaMaximo)
                .HasConversion<string>()
                .HasMaxLength(30);

            entity.HasData(
                new Gabinete { Id = 19, Nombre = "Cooler Master MasterBox Q300L", Modelo = "MCB-Q300L-KANN-S00", Precio = 49.99m, Cantidad = 10, CategoriaId = 7, MarcaId = 11, FactorFormaMaximo = FactorForma.MicroATX, MaxLongitudGpuMm = 310, IncluyeVentiladores = true },
                new Gabinete { Id = 20, Nombre = "Corsair 4000D Airflow", Modelo = "CC-9011200-WW", Precio = 94.99m, Cantidad = 10, CategoriaId = 7, MarcaId = 7, FactorFormaMaximo = FactorForma.ATX, MaxLongitudGpuMm = 360, IncluyeVentiladores = true },
                new Gabinete { Id = 21, Nombre = "MSI MAG PANO 100R PZ", Modelo = "MAG-PANO-100R-PZ", Precio = 139.99m, Cantidad = 10, CategoriaId = 7, MarcaId = 5, FactorFormaMaximo = FactorForma.EATX, MaxLongitudGpuMm = 380, IncluyeVentiladores = true }
            );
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

        modelBuilder.Entity<Armado>(entity =>
        {
            entity.ToTable("Armados");
            entity.HasKey(a => a.Id);

            entity.Property(a => a.Nombre)
                .IsRequired()
                .HasMaxLength(100)
                .HasDefaultValue("Mi PC");

            entity.Property(a => a.UserId)
                .HasMaxLength(450);

            entity.HasIndex(a => a.UserId);

            entity.Property(a => a.FechaCreacion)
                .IsRequired()
                .HasDefaultValueSql("NOW()");
        });

        modelBuilder.Entity<ArmadoProducto>(entity =>
        {
            entity.ToTable("ArmadosProductos");
            entity.HasKey(ap => new { ap.ArmadoId, ap.ProductoId });

            entity.Property(ap => ap.Cantidad)
                .IsRequired()
                .HasDefaultValue(1);

            entity.HasOne(ap => ap.Armado)
                .WithMany(a => a.Items)
                .HasForeignKey(ap => ap.ArmadoId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(ap => ap.Producto)
                .WithMany()
                .HasForeignKey(ap => ap.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}

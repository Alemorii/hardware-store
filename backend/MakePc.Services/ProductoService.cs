using MakePc.Data.Repositories;
using MakePc.Entities;
using MakePc.Entities.DTOs;
using MakePc.Services.Common;

namespace MakePc.Services;

/// <summary>
/// Servicio de negocio para operaciones CRUD sobre productos.
/// </summary>
public class ProductoService(
    IProductoRepository productoRepository,
    ICategoriaRepository categoriaRepository,
    IMarcaRepository marcaRepository) : IProductoService
{
    public async Task<IReadOnlyList<ProductoDto>> GetAllAsync(ProductoFiltroDto? filtro = null, CancellationToken cancellationToken = default)
    {
        var productos = await productoRepository.GetAllAsync(filtro, cancellationToken);
        return productos.Select(MapToDto).ToList();
    }

    public async Task<ProductoDetalleDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var producto = await productoRepository.GetByIdAsync(id, cancellationToken);
        return producto is null ? null : MapToDetalleDto(producto);
    }

    public async Task<ServiceResult<ProductoDto>> CreateAsync(ProductoInputDto dto, CancellationToken cancellationToken = default)
    {
        var validationError = await ValidateForeignKeysAsync(dto, cancellationToken);
        if (validationError is not null)
        {
            return validationError;
        }

        var entity = MapToEntity(dto);
        var created = await productoRepository.CreateAsync(entity, cancellationToken);
        return new ServiceResult<ProductoDto>(ServiceStatus.Success, MapToDto(created));
    }

    public async Task<ServiceResult<ProductoDto>> UpdateAsync(int id, ProductoInputDto dto, CancellationToken cancellationToken = default)
    {
        var validationError = await ValidateForeignKeysAsync(dto, cancellationToken);
        if (validationError is not null)
        {
            return validationError;
        }

        var entity = MapToEntity(dto, id);
        var updated = await productoRepository.UpdateAsync(entity, cancellationToken);
        if (updated is null)
        {
            return new ServiceResult<ProductoDto>(
                ServiceStatus.NotFound,
                ErrorMessage: $"No existe un producto con el id {id}.");
        }

        return new ServiceResult<ProductoDto>(ServiceStatus.Success, MapToDto(updated));
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        return await productoRepository.DeleteAsync(id, cancellationToken);
    }

    private async Task<ServiceResult<ProductoDto>?> ValidateForeignKeysAsync(ProductoInputDto dto, CancellationToken cancellationToken)
    {
        if (!await categoriaRepository.ExistsAsync(dto.CategoriaId, cancellationToken))
        {
            return new ServiceResult<ProductoDto>(
                ServiceStatus.ValidationError,
                ErrorMessage: $"La categoría con id {dto.CategoriaId} no existe.");
        }

        if (!await marcaRepository.ExistsAsync(dto.MarcaId, cancellationToken))
        {
            return new ServiceResult<ProductoDto>(
                ServiceStatus.ValidationError,
                ErrorMessage: $"La marca con id {dto.MarcaId} no existe.");
        }

        return null;
    }

    private static Producto MapToEntity(ProductoInputDto dto, int id = 0) => new()
    {
        Id = id,
        Nombre = dto.Nombre.Trim(),
        Modelo = string.IsNullOrWhiteSpace(dto.Modelo) ? null : dto.Modelo.Trim(),
        ImagenUrl = string.IsNullOrWhiteSpace(dto.ImagenUrl) ? null : dto.ImagenUrl.Trim(),
        Precio = dto.Precio,
        Cantidad = dto.Cantidad,
        CategoriaId = dto.CategoriaId,
        MarcaId = dto.MarcaId
    };

    internal static ProductoDto MapToDto(Producto producto) => PopulateBaseDto(new ProductoDto(), producto);

    internal static ProductoDetalleDto MapToDetalleDto(Producto producto)
    {
        var dto = PopulateBaseDto(new ProductoDetalleDto(), producto);
        dto.Specs = MapSpecs(producto);
        return dto;
    }

    private static TDto PopulateBaseDto<TDto>(TDto dto, Producto producto) where TDto : ProductoDto
    {
        dto.Id = producto.Id;
        dto.Nombre = producto.Nombre;
        dto.Modelo = producto.Modelo;
        dto.ImagenUrl = producto.ImagenUrl;
        dto.Precio = producto.Precio;
        dto.Cantidad = producto.Cantidad;
        dto.CategoriaId = producto.CategoriaId;
        dto.CategoriaNombre = producto.Categoria?.Nombre ?? string.Empty;
        dto.MarcaId = producto.MarcaId;
        dto.MarcaNombre = producto.Marca?.Nombre ?? string.Empty;
        return dto;
    }

    private static object? MapSpecs(Producto producto) => producto switch
    {
        Procesador cpu => new
        {
            socket = cpu.Socket.ToString(),
            nucleos = cpu.Nucleos,
            hilos = cpu.Hilos,
            frecuenciaBaseGhz = cpu.FrecuenciaBaseGhz,
            frecuenciaBoostGhz = cpu.FrecuenciaBoostGhz,
            tdpWatts = cpu.TdpWatts,
            graficosIntegrados = cpu.GraficosIntegrados
        },
        Motherboard mobo => new
        {
            socket = mobo.Socket.ToString(),
            tipoMemoria = mobo.TipoMemoria.ToString(),
            factorForma = mobo.FactorForma.ToString(),
            slotsRam = mobo.SlotsRam,
            maxRamGb = mobo.MaxRamGb,
            slotsM2 = mobo.SlotsM2,
            chipset = mobo.Chipset
        },
        MemoriaRam ram => new
        {
            tipo = ram.Tipo.ToString(),
            capacidadGb = ram.CapacidadGb,
            modulos = ram.Modulos,
            frecuenciaMhz = ram.FrecuenciaMhz,
            latenciaCl = ram.LatenciaCl
        },
        PlacaDeVideo gpu => new
        {
            vramGb = gpu.VramGb,
            longitudMm = gpu.LongitudMm,
            tdpWatts = gpu.TdpWatts,
            chipset = gpu.Chipset
        },
        Almacenamiento storage => new
        {
            tipo = storage.Tipo.ToString(),
            capacidadGb = storage.CapacidadGb,
            lecturaMbS = storage.LecturaMbS,
            escrituraMbS = storage.EscrituraMbS
        },
        Fuente psu => new
        {
            potenciaWatts = psu.PotenciaWatts,
            certificacion = psu.Certificacion,
            modular = psu.Modular
        },
        Gabinete gab => new
        {
            factorFormaMaximo = gab.FactorFormaMaximo.ToString(),
            maxLongitudGpuMm = gab.MaxLongitudGpuMm,
            incluyeVentiladores = gab.IncluyeVentiladores
        },
        _ => null
    };
}

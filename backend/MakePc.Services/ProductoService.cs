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
    ICategoriaRepository categoriaRepository) : IProductoService
{
    public async Task<IReadOnlyList<ProductoDto>> GetAllAsync(int? categoriaId = null, CancellationToken cancellationToken = default)
    {
        var productos = await productoRepository.GetAllAsync(categoriaId, cancellationToken);
        return productos.Select(MapToDto).ToList();
    }

    public async Task<ProductoDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var producto = await productoRepository.GetByIdAsync(id, cancellationToken);
        return producto is null ? null : MapToDto(producto);
    }

    public async Task<ServiceResult<ProductoDto>> CreateAsync(ProductoInputDto dto, CancellationToken cancellationToken = default)
    {
        if (!await categoriaRepository.ExistsAsync(dto.CategoriaId, cancellationToken))
        {
            return new ServiceResult<ProductoDto>(
                ServiceStatus.ValidationError,
                ErrorMessage: $"La categoría con id {dto.CategoriaId} no existe.");
        }

        var entity = new Producto
        {
            Nombre = dto.Nombre.Trim(),
            Precio = dto.Precio,
            Cantidad = dto.Cantidad,
            CategoriaId = dto.CategoriaId
        };

        var created = await productoRepository.CreateAsync(entity, cancellationToken);
        return new ServiceResult<ProductoDto>(ServiceStatus.Success, MapToDto(created));
    }

    public async Task<ServiceResult<ProductoDto>> UpdateAsync(int id, ProductoInputDto dto, CancellationToken cancellationToken = default)
    {
        if (!await categoriaRepository.ExistsAsync(dto.CategoriaId, cancellationToken))
        {
            return new ServiceResult<ProductoDto>(
                ServiceStatus.ValidationError,
                ErrorMessage: $"La categoría con id {dto.CategoriaId} no existe.");
        }

        var entity = new Producto
        {
            Id = id,
            Nombre = dto.Nombre.Trim(),
            Precio = dto.Precio,
            Cantidad = dto.Cantidad,
            CategoriaId = dto.CategoriaId
        };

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

    private static ProductoDto MapToDto(Producto producto) => new()
    {
        Id = producto.Id,
        Nombre = producto.Nombre,
        Precio = producto.Precio,
        Cantidad = producto.Cantidad,
        CategoriaId = producto.CategoriaId,
        CategoriaNombre = producto.Categoria?.Nombre ?? string.Empty
    };
}

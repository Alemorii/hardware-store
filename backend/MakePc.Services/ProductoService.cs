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

    private static ProductoDto MapToDto(Producto producto) => new()
    {
        Id = producto.Id,
        Nombre = producto.Nombre,
        Modelo = producto.Modelo,
        ImagenUrl = producto.ImagenUrl,
        Precio = producto.Precio,
        Cantidad = producto.Cantidad,
        CategoriaId = producto.CategoriaId,
        CategoriaNombre = producto.Categoria?.Nombre ?? string.Empty,
        MarcaId = producto.MarcaId,
        MarcaNombre = producto.Marca?.Nombre ?? string.Empty
    };
}

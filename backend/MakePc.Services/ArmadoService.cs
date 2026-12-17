using MakePc.Data.Repositories;
using MakePc.Entities;
using MakePc.Entities.DTOs;
using MakePc.Services.Common;

namespace MakePc.Services;

/// <summary>
/// Servicio de negocio para gestionar armados de PC, sus ítems y compatibilidad.
/// </summary>
public class ArmadoService(
    IArmadoRepository armadoRepository,
    IProductoRepository productoRepository,
    ICategoriaRepository categoriaRepository,
    ICompatibilidadService compatibilidadService) : IArmadoService
{
    public async Task<IReadOnlyList<ArmadoDto>> GetAllAsync(string userId, CancellationToken cancellationToken = default)
    {
        var armados = await armadoRepository.GetAllAsync(userId, cancellationToken);
        return armados.Select(MapToDto).ToList();
    }

    public async Task<ArmadoDto?> GetByIdAsync(int id, string userId, CancellationToken cancellationToken = default)
    {
        var armado = await GetOwnedArmadoAsync(id, userId, cancellationToken);
        return armado is null ? null : MapToDto(armado);
    }

    public async Task<ArmadoDto> CreateAsync(ArmadoInputDto dto, string userId, CancellationToken cancellationToken = default)
    {
        var armado = new Armado
        {
            Nombre = dto.Nombre.Trim(),
            UserId = userId,
            FechaCreacion = DateTime.UtcNow
        };

        var created = await armadoRepository.CreateAsync(armado, cancellationToken);
        return MapToDto(created);
    }

    public async Task<ServiceResult<ArmadoDto>> UpdateAsync(int id, string userId, ArmadoInputDto dto, CancellationToken cancellationToken = default)
    {
        if (await GetOwnedArmadoAsync(id, userId, cancellationToken) is null)
        {
            return ArmadoNotFound<ArmadoDto>(id);
        }

        var updated = await armadoRepository.UpdateNombreAsync(id, dto.Nombre.Trim(), cancellationToken);
        return new ServiceResult<ArmadoDto>(ServiceStatus.Success, MapToDto(updated!));
    }

    public async Task<bool> DeleteAsync(int id, string userId, CancellationToken cancellationToken = default)
    {
        if (await GetOwnedArmadoAsync(id, userId, cancellationToken) is null)
        {
            return false;
        }

        return await armadoRepository.DeleteAsync(id, cancellationToken);
    }

    public async Task<ServiceResult<ArmadoDto>> AddOrUpdateItemAsync(
        int armadoId,
        string userId,
        ArmadoItemInputDto dto,
        CancellationToken cancellationToken = default)
    {
        var armado = await GetOwnedArmadoAsync(armadoId, userId, cancellationToken);
        if (armado is null)
        {
            return ArmadoNotFound<ArmadoDto>(armadoId);
        }

        var producto = await productoRepository.GetByIdAsync(dto.ProductoId, cancellationToken);
        if (producto is null)
        {
            return new ServiceResult<ArmadoDto>(
                ServiceStatus.ValidationError,
                ErrorMessage: $"El producto con id {dto.ProductoId} no existe.");
        }

        var maxCantidad = producto.Categoria?.MaxCantidad ?? 1;
        var cantidadOtrosEnCategoria = armado.Items
            .Where(i => i.Producto?.CategoriaId == producto.CategoriaId && i.ProductoId != producto.Id)
            .Sum(i => i.Cantidad);

        if (maxCantidad == 1)
        {
            if (dto.Cantidad > 1)
            {
                return new ServiceResult<ArmadoDto>(
                    ServiceStatus.ValidationError,
                    ErrorMessage: $"La categoría '{producto.Categoria?.Nombre}' solo permite 1 unidad por armado.");
            }

            await armadoRepository.RemoveItemsByCategoriaAsync(armadoId, producto.CategoriaId, producto.Id, cancellationToken);
        }
        else if (cantidadOtrosEnCategoria + dto.Cantidad > maxCantidad)
        {
            return new ServiceResult<ArmadoDto>(
                ServiceStatus.ValidationError,
                ErrorMessage: $"La categoría '{producto.Categoria?.Nombre}' admite como máximo {maxCantidad} unidades por armado.");
        }

        await armadoRepository.AddOrUpdateItemAsync(armadoId, dto.ProductoId, dto.Cantidad, cancellationToken);
        var actualizado = await armadoRepository.GetByIdAsync(armadoId, cancellationToken);
        return new ServiceResult<ArmadoDto>(ServiceStatus.Success, MapToDto(actualizado!));
    }

    public async Task<ServiceResult<ArmadoDto>> RemoveItemAsync(
        int armadoId,
        string userId,
        int productoId,
        CancellationToken cancellationToken = default)
    {
        if (await GetOwnedArmadoAsync(armadoId, userId, cancellationToken) is null)
        {
            return ArmadoNotFound<ArmadoDto>(armadoId);
        }

        var removed = await armadoRepository.RemoveItemAsync(armadoId, productoId, cancellationToken);
        if (!removed)
        {
            return new ServiceResult<ArmadoDto>(
                ServiceStatus.NotFound,
                ErrorMessage: $"El producto con id {productoId} no está en el armado {armadoId}.");
        }

        var actualizado = await armadoRepository.GetByIdAsync(armadoId, cancellationToken);
        return new ServiceResult<ArmadoDto>(ServiceStatus.Success, MapToDto(actualizado!));
    }

    public async Task<ServiceResult<IReadOnlyList<ProductoDetalleDto>>> GetOpcionesCompatiblesAsync(
        int armadoId,
        string userId,
        int categoriaId,
        CancellationToken cancellationToken = default)
    {
        var armado = await GetOwnedArmadoAsync(armadoId, userId, cancellationToken);
        if (armado is null)
        {
            return ArmadoNotFound<IReadOnlyList<ProductoDetalleDto>>(armadoId);
        }

        if (!await categoriaRepository.ExistsAsync(categoriaId, cancellationToken))
        {
            return new ServiceResult<IReadOnlyList<ProductoDetalleDto>>(
                ServiceStatus.ValidationError,
                ErrorMessage: $"La categoría con id {categoriaId} no existe.");
        }

        var candidatos = await productoRepository.GetAllAsync(
            new ProductoFiltroDto { CategoriaId = categoriaId },
            cancellationToken);

        var compatibles = candidatos
            .Where(p => compatibilidadService.EsCompatibleConArmado(armado, p))
            .Select(ProductoService.MapToDetalleDto)
            .ToList();

        return new ServiceResult<IReadOnlyList<ProductoDetalleDto>>(ServiceStatus.Success, compatibles);
    }

    public async Task<ValidacionArmadoDto?> ValidarAsync(int armadoId, string userId, CancellationToken cancellationToken = default)
    {
        var armado = await GetOwnedArmadoAsync(armadoId, userId, cancellationToken);
        return armado is null ? null : compatibilidadService.Validar(armado);
    }

    private async Task<Armado?> GetOwnedArmadoAsync(int id, string userId, CancellationToken cancellationToken)
    {
        var armado = await armadoRepository.GetByIdAsync(id, cancellationToken);
        return armado is null || armado.UserId != userId ? null : armado;
    }

    private static ServiceResult<T> ArmadoNotFound<T>(int id) => new(
        ServiceStatus.NotFound,
        ErrorMessage: $"No existe un armado con el id {id}.");

    private ArmadoDto MapToDto(Armado armado)
    {
        var items = armado.Items
            .Where(i => i.Producto is not null)
            .OrderBy(i => i.Producto!.Categoria?.OrdenPaso ?? int.MaxValue)
            .ThenBy(i => i.ProductoId)
            .Select(i => new ArmadoItemDto
            {
                ProductoId = i.ProductoId,
                ProductoNombre = i.Producto!.Nombre,
                Modelo = i.Producto.Modelo,
                ImagenUrl = i.Producto.ImagenUrl,
                Precio = i.Producto.Precio,
                Cantidad = i.Cantidad,
                Subtotal = i.Producto.Precio * i.Cantidad,
                CategoriaId = i.Producto.CategoriaId,
                CategoriaNombre = i.Producto.Categoria?.Nombre ?? string.Empty,
                OrdenPaso = i.Producto.Categoria?.OrdenPaso,
                MarcaNombre = i.Producto.Marca?.Nombre ?? string.Empty
            })
            .ToList();

        return new ArmadoDto
        {
            Id = armado.Id,
            Nombre = armado.Nombre,
            UserId = armado.UserId,
            FechaCreacion = armado.FechaCreacion,
            Total = items.Sum(i => i.Subtotal),
            Items = items,
            Validacion = compatibilidadService.Validar(armado)
        };
    }
}

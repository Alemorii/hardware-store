using MakePc.Data.Repositories;
using MakePc.Entities;
using MakePc.Entities.DTOs;
using MakePc.Services.Common;

namespace MakePc.Services;

/// <summary>
/// Servicio de negocio para operaciones CRUD sobre categorías.
/// </summary>
public class CategoriaService(ICategoriaRepository categoriaRepository) : ICategoriaService
{
    public async Task<IReadOnlyList<CategoriaDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var categorias = await categoriaRepository.GetAllAsync(cancellationToken);
        return categorias.Select(MapToDto).ToList();
    }

    public async Task<CategoriaDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var categoria = await categoriaRepository.GetByIdAsync(id, cancellationToken);
        return categoria is null ? null : MapToDto(categoria);
    }

    public async Task<ServiceResult<CategoriaDto>> CreateAsync(CategoriaInputDto dto, CancellationToken cancellationToken = default)
    {
        var nombre = dto.Nombre.Trim();
        if (await categoriaRepository.ExistsByNameAsync(nombre, null, cancellationToken))
        {
            return new ServiceResult<CategoriaDto>(
                ServiceStatus.Conflict,
                ErrorMessage: $"Ya existe una categoría con el nombre '{nombre}'.");
        }

        var created = await categoriaRepository.CreateAsync(new Categoria { Nombre = nombre }, cancellationToken);
        return new ServiceResult<CategoriaDto>(ServiceStatus.Success, MapToDto(created));
    }

    public async Task<ServiceResult<CategoriaDto>> UpdateAsync(int id, CategoriaInputDto dto, CancellationToken cancellationToken = default)
    {
        var nombre = dto.Nombre.Trim();
        if (await categoriaRepository.ExistsByNameAsync(nombre, id, cancellationToken))
        {
            return new ServiceResult<CategoriaDto>(
                ServiceStatus.Conflict,
                ErrorMessage: $"Ya existe otra categoría con el nombre '{nombre}'.");
        }

        var updated = await categoriaRepository.UpdateAsync(new Categoria { Id = id, Nombre = nombre }, cancellationToken);
        if (updated is null)
        {
            return new ServiceResult<CategoriaDto>(
                ServiceStatus.NotFound,
                ErrorMessage: $"No existe una categoría con el id {id}.");
        }

        return new ServiceResult<CategoriaDto>(ServiceStatus.Success, MapToDto(updated));
    }

    public async Task<ServiceResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (await categoriaRepository.HasProductosAsync(id, cancellationToken))
        {
            return new ServiceResult<bool>(
                ServiceStatus.Conflict,
                ErrorMessage: "No se puede eliminar la categoría porque tiene productos asociados.");
        }

        var deleted = await categoriaRepository.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            return new ServiceResult<bool>(
                ServiceStatus.NotFound,
                ErrorMessage: $"No existe una categoría con el id {id}.");
        }

        return new ServiceResult<bool>(ServiceStatus.Success, true);
    }

    private static CategoriaDto MapToDto(Categoria categoria) => new()
    {
        Id = categoria.Id,
        Nombre = categoria.Nombre,
        OrdenPaso = categoria.OrdenPaso,
        MaxCantidad = categoria.MaxCantidad
    };
}

using MakePc.Entities.DTOs;
using MakePc.Services.Common;

namespace MakePc.Services;

/// <summary>
/// Contrato de lógica de negocio para la gestión de categorías.
/// </summary>
public interface ICategoriaService
{
    Task<IReadOnlyList<CategoriaDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<CategoriaDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ServiceResult<CategoriaDto>> CreateAsync(CategoriaInputDto dto, CancellationToken cancellationToken = default);
    Task<ServiceResult<CategoriaDto>> UpdateAsync(int id, CategoriaInputDto dto, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

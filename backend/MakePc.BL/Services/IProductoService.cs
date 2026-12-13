using MakePc.BL.Common;
using MakePc.BL.DTOs;

namespace MakePc.BL.Services;

/// <summary>
/// Contrato de lógica de negocio para la gestión de productos.
/// </summary>
public interface IProductoService
{
    Task<IReadOnlyList<ProductoDto>> GetAllAsync(int? categoriaId = null, CancellationToken cancellationToken = default);
    Task<ProductoDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ServiceResult<ProductoDto>> CreateAsync(ProductoInputDto dto, CancellationToken cancellationToken = default);
    Task<ServiceResult<ProductoDto>> UpdateAsync(int id, ProductoInputDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

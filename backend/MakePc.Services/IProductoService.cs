using MakePc.Entities.DTOs;
using MakePc.Services.Common;

namespace MakePc.Services;

/// <summary>
/// Contrato de lógica de negocio para la gestión de productos.
/// </summary>
public interface IProductoService
{
    Task<IReadOnlyList<ProductoDto>> GetAllAsync(ProductoFiltroDto? filtro = null, CancellationToken cancellationToken = default);
    Task<ProductoDetalleDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ServiceResult<ProductoDto>> CreateAsync(ProductoInputDto dto, CancellationToken cancellationToken = default);
    Task<ServiceResult<ProductoDto>> UpdateAsync(int id, ProductoInputDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

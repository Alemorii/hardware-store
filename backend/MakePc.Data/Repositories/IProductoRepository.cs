using MakePc.Entities;
using MakePc.Entities.DTOs;

namespace MakePc.Data.Repositories;

/// <summary>
/// Contrato de acceso a datos para la entidad <see cref="Producto"/>.
/// </summary>
public interface IProductoRepository
{
    Task<IReadOnlyList<Producto>> GetAllAsync(ProductoFiltroDto? filtro = null, CancellationToken cancellationToken = default);
    Task<Producto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Producto> CreateAsync(Producto producto, CancellationToken cancellationToken = default);
    Task<Producto?> UpdateAsync(Producto producto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

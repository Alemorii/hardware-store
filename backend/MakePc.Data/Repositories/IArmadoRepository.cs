using MakePc.Entities;

namespace MakePc.Data.Repositories;

/// <summary>
/// Contrato de acceso a datos para la entidad <see cref="Armado"/>.
/// </summary>
public interface IArmadoRepository
{
    Task<IReadOnlyList<Armado>> GetAllAsync(string? userId = null, CancellationToken cancellationToken = default);
    Task<Armado?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Armado> CreateAsync(Armado armado, CancellationToken cancellationToken = default);
    Task<Armado?> UpdateNombreAsync(int id, string nombre, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task AddOrUpdateItemAsync(int armadoId, int productoId, int cantidad, CancellationToken cancellationToken = default);
    Task RemoveItemsByCategoriaAsync(int armadoId, int categoriaId, int? exceptProductoId = null, CancellationToken cancellationToken = default);
    Task<bool> RemoveItemAsync(int armadoId, int productoId, CancellationToken cancellationToken = default);
}

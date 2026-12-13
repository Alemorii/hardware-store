using MakePc.DAL.Entities;

namespace MakePc.DAL.Repositories;

/// <summary>
/// Contrato de acceso a datos para la entidad <see cref="Categoria"/>.
/// </summary>
public interface ICategoriaRepository
{
    Task<IReadOnlyList<Categoria>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Categoria?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(string nombre, int? excludeId = null, CancellationToken cancellationToken = default);
    Task<bool> HasProductosAsync(int id, CancellationToken cancellationToken = default);
    Task<Categoria> CreateAsync(Categoria categoria, CancellationToken cancellationToken = default);
    Task<Categoria?> UpdateAsync(Categoria categoria, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

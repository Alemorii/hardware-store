using MakePc.Entities;

namespace MakePc.Data.Repositories;

/// <summary>
/// Contrato de acceso a datos para la entidad <see cref="Marca"/>.
/// </summary>
public interface IMarcaRepository
{
    Task<IReadOnlyList<Marca>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Marca?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
}

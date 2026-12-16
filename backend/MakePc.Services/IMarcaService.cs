using MakePc.Entities.DTOs;

namespace MakePc.Services;

/// <summary>
/// Contrato de lógica de negocio para consultar marcas.
/// </summary>
public interface IMarcaService
{
    Task<IReadOnlyList<MarcaDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<MarcaDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}

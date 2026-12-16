using MakePc.Entities.DTOs;
using MakePc.Services.Common;

namespace MakePc.Services;

/// <summary>
/// Contrato de lógica de negocio para gestionar armados de PC y sus componentes.
/// </summary>
public interface IArmadoService
{
    Task<IReadOnlyList<ArmadoDto>> GetAllAsync(string? userId = null, CancellationToken cancellationToken = default);
    Task<ArmadoDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ArmadoDto> CreateAsync(ArmadoInputDto dto, string? userId = null, CancellationToken cancellationToken = default);
    Task<ServiceResult<ArmadoDto>> UpdateAsync(int id, ArmadoInputDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<ServiceResult<ArmadoDto>> AddOrUpdateItemAsync(int armadoId, ArmadoItemInputDto dto, CancellationToken cancellationToken = default);
    Task<ServiceResult<ArmadoDto>> RemoveItemAsync(int armadoId, int productoId, CancellationToken cancellationToken = default);
    Task<ServiceResult<IReadOnlyList<ProductoDto>>> GetOpcionesCompatiblesAsync(int armadoId, int categoriaId, CancellationToken cancellationToken = default);
    Task<ValidacionArmadoDto?> ValidarAsync(int armadoId, CancellationToken cancellationToken = default);
}

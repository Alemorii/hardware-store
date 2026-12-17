using MakePc.Entities.DTOs;
using MakePc.Services.Common;

namespace MakePc.Services;

/// <summary>
/// Contrato de lógica de negocio para gestionar armados de PC y sus componentes.
/// </summary>
public interface IArmadoService
{
    Task<IReadOnlyList<ArmadoDto>> GetAllAsync(string userId, CancellationToken cancellationToken = default);
    Task<ArmadoDto?> GetByIdAsync(int id, string userId, CancellationToken cancellationToken = default);
    Task<ArmadoDto> CreateAsync(ArmadoInputDto dto, string userId, CancellationToken cancellationToken = default);
    Task<ServiceResult<ArmadoDto>> UpdateAsync(int id, string userId, ArmadoInputDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, string userId, CancellationToken cancellationToken = default);
    Task<ServiceResult<ArmadoDto>> AddOrUpdateItemAsync(int armadoId, string userId, ArmadoItemInputDto dto, CancellationToken cancellationToken = default);
    Task<ServiceResult<ArmadoDto>> RemoveItemAsync(int armadoId, string userId, int productoId, CancellationToken cancellationToken = default);
    Task<ServiceResult<IReadOnlyList<ProductoDetalleDto>>> GetOpcionesCompatiblesAsync(int armadoId, string userId, int categoriaId, CancellationToken cancellationToken = default);
    Task<ValidacionArmadoDto?> ValidarAsync(int armadoId, string userId, CancellationToken cancellationToken = default);
}

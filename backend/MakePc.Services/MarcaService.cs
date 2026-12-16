using MakePc.Data.Repositories;
using MakePc.Entities;
using MakePc.Entities.DTOs;

namespace MakePc.Services;

/// <summary>
/// Servicio de negocio para consultar marcas.
/// </summary>
public class MarcaService(IMarcaRepository marcaRepository) : IMarcaService
{
    public async Task<IReadOnlyList<MarcaDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var marcas = await marcaRepository.GetAllAsync(cancellationToken);
        return marcas.Select(MapToDto).ToList();
    }

    public async Task<MarcaDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var marca = await marcaRepository.GetByIdAsync(id, cancellationToken);
        return marca is null ? null : MapToDto(marca);
    }

    private static MarcaDto MapToDto(Marca marca) => new()
    {
        Id = marca.Id,
        Nombre = marca.Nombre
    };
}

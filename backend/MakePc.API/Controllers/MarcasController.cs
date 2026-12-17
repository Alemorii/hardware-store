using MakePc.Entities.DTOs;
using MakePc.Services;
using Microsoft.AspNetCore.Mvc;

namespace MakePc.API.Controllers;

/// <summary>
/// Endpoints REST de solo lectura para consultar las marcas disponibles.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class MarcasController(IMarcaService marcaService) : ApiControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<MarcaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<MarcaDto>>> GetAll(CancellationToken cancellationToken)
    {
        var marcas = await marcaService.GetAllAsync(cancellationToken);
        return Ok(marcas);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(MarcaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MarcaDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var marca = await marcaService.GetByIdAsync(id, cancellationToken);
        if (marca is null)
        {
            return ProblemResult(StatusCodes.Status404NotFound, "Marca no encontrada", $"No existe una marca con el id {id}.");
        }

        return Ok(marca);
    }
}

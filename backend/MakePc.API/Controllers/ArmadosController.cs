using MakePc.Entities.DTOs;
using MakePc.Services;
using Microsoft.AspNetCore.Mvc;

namespace MakePc.API.Controllers;

/// <summary>
/// Endpoints REST para gestionar armados de PC, sus componentes y compatibilidad.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ArmadosController(IArmadoService armadoService) : ApiControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ArmadoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ArmadoDto>>> GetAll(CancellationToken cancellationToken)
    {
        var armados = await armadoService.GetAllAsync(null, cancellationToken);
        return Ok(armados);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ArmadoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ArmadoDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var armado = await armadoService.GetByIdAsync(id, cancellationToken);
        if (armado is null)
        {
            return ProblemResult(StatusCodes.Status404NotFound, "Armado no encontrado", $"No existe un armado con el id {id}.");
        }

        return Ok(armado);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ArmadoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ArmadoDto>> Create(
        [FromBody] ArmadoInputDto dto,
        CancellationToken cancellationToken)
    {
        var created = await armadoService.CreateAsync(dto, null, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ArmadoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ArmadoDto>> Update(
        int id,
        [FromBody] ArmadoInputDto dto,
        CancellationToken cancellationToken)
    {
        var result = await armadoService.UpdateAsync(id, dto, cancellationToken);
        return FromServiceResult(result);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await armadoService.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            return ProblemResult(StatusCodes.Status404NotFound, "Armado no encontrado", $"No existe un armado con el id {id}.");
        }

        return NoContent();
    }

    [HttpPost("{id:int}/items")]
    [ProducesResponseType(typeof(ArmadoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ArmadoDto>> AddOrUpdateItem(
        int id,
        [FromBody] ArmadoItemInputDto dto,
        CancellationToken cancellationToken)
    {
        var result = await armadoService.AddOrUpdateItemAsync(id, dto, cancellationToken);
        return FromServiceResult(result);
    }

    [HttpDelete("{id:int}/items/{productoId:int}")]
    [ProducesResponseType(typeof(ArmadoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ArmadoDto>> RemoveItem(
        int id,
        int productoId,
        CancellationToken cancellationToken)
    {
        var result = await armadoService.RemoveItemAsync(id, productoId, cancellationToken);
        return FromServiceResult(result);
    }

    [HttpGet("{id:int}/opciones")]
    [ProducesResponseType(typeof(IReadOnlyList<ProductoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<ProductoDto>>> GetOpcionesCompatibles(
        int id,
        [FromQuery] int categoriaId,
        CancellationToken cancellationToken)
    {
        var result = await armadoService.GetOpcionesCompatiblesAsync(id, categoriaId, cancellationToken);
        return FromServiceResult(result);
    }

    [HttpGet("{id:int}/validacion")]
    [ProducesResponseType(typeof(ValidacionArmadoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValidacionArmadoDto>> Validar(int id, CancellationToken cancellationToken)
    {
        var validacion = await armadoService.ValidarAsync(id, cancellationToken);
        if (validacion is null)
        {
            return ProblemResult(StatusCodes.Status404NotFound, "Armado no encontrado", $"No existe un armado con el id {id}.");
        }

        return Ok(validacion);
    }
}

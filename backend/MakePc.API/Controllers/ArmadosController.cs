using System.Security.Claims;
using MakePc.Entities.DTOs;
using MakePc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MakePc.API.Controllers;

/// <summary>
/// Endpoints REST protegidos para gestionar armados de PC, sus componentes y compatibilidad.
/// </summary>
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ArmadosController(IArmadoService armadoService) : ApiControllerBase
{
    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ArmadoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ArmadoDto>>> GetAll(CancellationToken cancellationToken)
    {
        var armados = await armadoService.GetAllAsync(CurrentUserId, cancellationToken);
        return Ok(armados);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ArmadoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ArmadoDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var armado = await armadoService.GetByIdAsync(id, CurrentUserId, cancellationToken);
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
        var created = await armadoService.CreateAsync(dto, CurrentUserId, cancellationToken);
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
        var result = await armadoService.UpdateAsync(id, CurrentUserId, dto, cancellationToken);
        return FromServiceResult(result);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await armadoService.DeleteAsync(id, CurrentUserId, cancellationToken);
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
        var result = await armadoService.AddOrUpdateItemAsync(id, CurrentUserId, dto, cancellationToken);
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
        var result = await armadoService.RemoveItemAsync(id, CurrentUserId, productoId, cancellationToken);
        return FromServiceResult(result);
    }

    [HttpGet("{id:int}/opciones")]
    [ProducesResponseType(typeof(IReadOnlyList<ProductoDetalleDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<ProductoDetalleDto>>> GetOpcionesCompatibles(
        int id,
        [FromQuery] int categoriaId,
        CancellationToken cancellationToken)
    {
        var result = await armadoService.GetOpcionesCompatiblesAsync(id, CurrentUserId, categoriaId, cancellationToken);
        return FromServiceResult(result);
    }

    [HttpGet("{id:int}/validacion")]
    [ProducesResponseType(typeof(ValidacionArmadoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValidacionArmadoDto>> Validar(int id, CancellationToken cancellationToken)
    {
        var validacion = await armadoService.ValidarAsync(id, CurrentUserId, cancellationToken);
        if (validacion is null)
        {
            return ProblemResult(StatusCodes.Status404NotFound, "Armado no encontrado", $"No existe un armado con el id {id}.");
        }

        return Ok(validacion);
    }
}

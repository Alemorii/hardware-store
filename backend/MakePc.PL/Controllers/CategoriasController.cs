using MakePc.BL.Common;
using MakePc.BL.DTOs;
using MakePc.BL.Services;
using Microsoft.AspNetCore.Mvc;

namespace MakePc.PL.Controllers;

/// <summary>
/// Endpoints REST para gestionar las categorías de productos.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CategoriasController(ICategoriaService categoriaService) : ApiControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CategoriaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CategoriaDto>>> GetAll(CancellationToken cancellationToken)
    {
        var categorias = await categoriaService.GetAllAsync(cancellationToken);
        return Ok(categorias);
    }
    //obtener una categoria por id
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CategoriaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoriaDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var categoria = await categoriaService.GetByIdAsync(id, cancellationToken);
        if (categoria is null)
        {
            return ProblemResult(StatusCodes.Status404NotFound, "Categoría no encontrada", $"No existe una categoría con el id {id}.");
        }

        return Ok(categoria);
    }
    //crear un producto
    [HttpPost]
    [ProducesResponseType(typeof(CategoriaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoriaDto>> Create(
        [FromBody] CategoriaInputDto dto,
        CancellationToken cancellationToken)
    {
        var result = await categoriaService.CreateAsync(dto, cancellationToken);
        if (result.Status != ServiceStatus.Success)
        {
            return FromServiceResult(result);
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
    }
    //actualizar una categoria
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(CategoriaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoriaDto>> Update(
        int id,
        [FromBody] CategoriaInputDto dto,
        CancellationToken cancellationToken)
    {
        var result = await categoriaService.UpdateAsync(id, dto, cancellationToken);
        return FromServiceResult(result);
    }
    //borrar una categoria
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await categoriaService.DeleteAsync(id, cancellationToken);
        if (result.Status == ServiceStatus.Success)
        {
            return NoContent();
        }

        return FromServiceResult(result).Result!;
    }
}

using MakePc.Entities.DTOs;
using MakePc.Services;
using MakePc.Services.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MakePc.API.Controllers;

/// <summary>
/// Endpoints REST para gestionar los productos de la tienda.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ProductosController(IProductoService productoService) : ApiControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ProductoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ProductoDto>>> GetAll(
        [FromQuery] ProductoFiltroDto filtro,
        CancellationToken cancellationToken)
    {
        var productos = await productoService.GetAllAsync(filtro, cancellationToken);
        return Ok(productos);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductoDetalleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductoDetalleDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var producto = await productoService.GetByIdAsync(id, cancellationToken);
        if (producto is null)
        {
            return ProblemResult(StatusCodes.Status404NotFound, "Producto no encontrado", $"No existe un producto con el id {id}.");
        }

        return Ok(producto);
    }

    [Authorize]
    [HttpPost]
    [ProducesResponseType(typeof(ProductoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ProductoDto>> Create(
        [FromBody] ProductoInputDto dto,
        CancellationToken cancellationToken)
    {
        var result = await productoService.CreateAsync(dto, cancellationToken);
        if (result.Status != ServiceStatus.Success)
        {
            return FromServiceResult(result);
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
    }

    [Authorize]
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ProductoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductoDto>> Update(
        int id,
        [FromBody] ProductoInputDto dto,
        CancellationToken cancellationToken)
    {
        var result = await productoService.UpdateAsync(id, dto, cancellationToken);
        return FromServiceResult(result);
    }

    [Authorize]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await productoService.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            return ProblemResult(StatusCodes.Status404NotFound, "Producto no encontrado", $"No existe un producto con el id {id}.");
        }

        return NoContent();
    }
}

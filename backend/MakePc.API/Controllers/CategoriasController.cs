using MakePc.Entities.DTOs;
using MakePc.Services;
using MakePc.Services.Common;
using Microsoft.AspNetCore.Mvc;

namespace MakePc.API.Controllers;

/// <summary>
/// Endpoints REST de solo lectura para consultar las categorías de productos.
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
}

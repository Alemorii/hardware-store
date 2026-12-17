namespace MakePc.Entities.DTOs;

/// <summary>
/// Filtros opcionales para consultar el listado de productos.
/// </summary>
public class ProductoFiltroDto
{
    public int? CategoriaId { get; set; }
    public int? MarcaId { get; set; }
    public string? Busqueda { get; set; }
    public decimal? PrecioMin { get; set; }
    public decimal? PrecioMax { get; set; }
}

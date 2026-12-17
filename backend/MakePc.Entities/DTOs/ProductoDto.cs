namespace MakePc.Entities.DTOs;

/// <summary>
/// DTO de salida para exponer los datos de un producto junto a su categoría.
/// </summary>
public class ProductoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Modelo { get; set; }
    public string? ImagenUrl { get; set; }
    public decimal Precio { get; set; }
    public int Cantidad { get; set; }
    public int CategoriaId { get; set; }
    public string CategoriaNombre { get; set; } = string.Empty;
    public int MarcaId { get; set; }
    public string MarcaNombre { get; set; } = string.Empty;
}

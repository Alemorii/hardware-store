namespace MakePc.Entities.DTOs;

/// <summary>
/// DTO de salida para un componente incluido en un armado.
/// </summary>
public class ArmadoItemDto
{
    public int ProductoId { get; set; }
    public string ProductoNombre { get; set; } = string.Empty;
    public string? Modelo { get; set; }
    public string? ImagenUrl { get; set; }
    public decimal Precio { get; set; }
    public int Cantidad { get; set; }
    public decimal Subtotal { get; set; }
    public int CategoriaId { get; set; }
    public string CategoriaNombre { get; set; } = string.Empty;
    public int? OrdenPaso { get; set; }
    public string MarcaNombre { get; set; } = string.Empty;
}

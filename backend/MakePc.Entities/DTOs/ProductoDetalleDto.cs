namespace MakePc.Entities.DTOs;

/// <summary>
/// DTO de salida con el detalle completo de un producto, incluyendo sus especificaciones técnicas según tipo.
/// </summary>
public class ProductoDetalleDto : ProductoDto
{
    public object? Specs { get; set; }
}

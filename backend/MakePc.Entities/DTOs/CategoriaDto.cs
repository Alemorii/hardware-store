namespace MakePc.Entities.DTOs;

/// <summary>
/// DTO de salida para exponer los datos de una categoría.
/// </summary>
public class CategoriaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int? OrdenPaso { get; set; }
    public int MaxCantidad { get; set; }
}

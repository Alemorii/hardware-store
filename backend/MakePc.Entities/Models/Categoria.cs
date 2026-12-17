using System.ComponentModel.DataAnnotations;

namespace MakePc.Entities;

/// <summary>
/// Representa una categoría de productos de hardware (relación 1 a muchos con Producto).
/// </summary>
public class Categoria
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    public int? OrdenPaso { get; set; }

    [Range(1, int.MaxValue)]
    public int MaxCantidad { get; set; } = 1;

    public ICollection<Producto> Productos { get; set; } = new List<Producto>();
}

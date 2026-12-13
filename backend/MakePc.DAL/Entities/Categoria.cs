using System.ComponentModel.DataAnnotations;

namespace MakePc.DAL.Entities;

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

    public ICollection<Producto> Productos { get; set; } = new List<Producto>();
}

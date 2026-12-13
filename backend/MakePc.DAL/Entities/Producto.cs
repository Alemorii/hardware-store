using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MakePc.DAL.Entities;

/// <summary>
/// Representa un producto disponible en la tienda de hardware.
/// </summary>
public class Producto
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [Column(TypeName = "numeric(18,2)")]
    [Range(0.01, 999999999.99)]
    public decimal Precio { get; set; }

    [Range(0, int.MaxValue)]
    public int Cantidad { get; set; }

    [Required]
    public int CategoriaId { get; set; }

    [ForeignKey(nameof(CategoriaId))]
    public Categoria? Categoria { get; set; }
}

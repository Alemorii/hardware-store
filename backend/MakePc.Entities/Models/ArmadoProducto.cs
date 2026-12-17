using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MakePc.Entities;

/// <summary>
/// Relación muchos-a-muchos entre <see cref="Armado"/> y <see cref="Producto"/> con cantidad.
/// </summary>
public class ArmadoProducto
{
    public int ArmadoId { get; set; }

    [ForeignKey(nameof(ArmadoId))]
    public Armado? Armado { get; set; }

    public int ProductoId { get; set; }

    [ForeignKey(nameof(ProductoId))]
    public Producto? Producto { get; set; }

    [Range(1, int.MaxValue)]
    public int Cantidad { get; set; } = 1;
}

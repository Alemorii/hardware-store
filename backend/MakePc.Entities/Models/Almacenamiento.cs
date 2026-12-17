using System.ComponentModel.DataAnnotations;

namespace MakePc.Entities;

/// <summary>
/// Especificaciones técnicas de una unidad de almacenamiento (herencia TPT de <see cref="Producto"/>).
/// </summary>
public class Almacenamiento : Producto
{
    [Required]
    public TipoAlmacenamiento Tipo { get; set; }

    [Range(16, 65536)]
    public int CapacidadGb { get; set; }

    [Range(1, 30000)]
    public int? LecturaMbS { get; set; }

    [Range(1, 30000)]
    public int? EscrituraMbS { get; set; }
}

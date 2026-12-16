using System.ComponentModel.DataAnnotations;

namespace MakePc.Entities;

/// <summary>
/// Representa un fabricante o marca de componentes de hardware (relación 1 a muchos con Producto).
/// </summary>
public class Marca
{
    [Key]
    public int Id {get; set;}

    [Required]
    [MaxLength(100)]
    public string Nombre {get; set;} = string.Empty;

    public ICollection<Producto> Productos {get;set;} = new List<Producto>();
}
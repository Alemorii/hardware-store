using System.ComponentModel.DataAnnotations;

namespace MakePc.Entities;

/// <summary>
/// Representa un armado (build) de PC configurado por un usuario.
/// </summary>
public class Armado
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = "Mi PC";

    [MaxLength(450)]
    public string? UserId { get; set; }

    public DateTime FechaCreacion { get; set; }

    public ICollection<ArmadoProducto> Items { get; set; } = new List<ArmadoProducto>();
}

using System.ComponentModel.DataAnnotations;

namespace MakePc.Entities;

/// <summary>
/// Especificaciones técnicas de una fuente de alimentación (herencia TPT de <see cref="Producto"/>).
/// </summary>
public class Fuente : Producto
{
    [Range(100, 3000)]
    public int PotenciaWatts { get; set; }

    [MaxLength(50)]
    public string? Certificacion { get; set; }

    public bool Modular { get; set; }
}

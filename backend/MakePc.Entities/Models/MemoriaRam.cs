using System.ComponentModel.DataAnnotations;

namespace MakePc.Entities;

/// <summary>
/// Especificaciones técnicas de un módulo o kit de memoria RAM (herencia TPT de <see cref="Producto"/>).
/// </summary>
public class MemoriaRam : Producto
{
    [Required]
    public TipoMemoria Tipo { get; set; }

    [Range(1, 512)]
    public int CapacidadGb { get; set; }

    [Range(1, 8)]
    public int Modulos { get; set; } = 1;

    [Range(800, 12000)]
    public int FrecuenciaMhz { get; set; }

    [Range(1, 100)]
    public int? LatenciaCl { get; set; }
}

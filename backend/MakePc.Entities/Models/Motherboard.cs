using System.ComponentModel.DataAnnotations;

namespace MakePc.Entities;

/// <summary>
/// Especificaciones técnicas de una placa madre (herencia TPT de <see cref="Producto"/>).
/// </summary>
public class Motherboard : Producto
{
    [Required]
    public TipoSocket Socket { get; set; }

    [Required]
    public TipoMemoria TipoMemoria { get; set; }

    [Required]
    public FactorForma FactorForma { get; set; }

    [Range(1, 16)]
    public int SlotsRam { get; set; }

    [Range(8, 2048)]
    public int MaxRamGb { get; set; }

    [Range(0, 16)]
    public int SlotsM2 { get; set; }

    [MaxLength(50)]
    public string? Chipset { get; set; }
}

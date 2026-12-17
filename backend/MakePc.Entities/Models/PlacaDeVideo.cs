using System.ComponentModel.DataAnnotations;

namespace MakePc.Entities;

/// <summary>
/// Especificaciones técnicas de una placa de video (herencia TPT de <see cref="Producto"/>).
/// </summary>
public class PlacaDeVideo : Producto
{
    [Range(1, 128)]
    public int VramGb { get; set; }

    [Range(50, 500)]
    public int LongitudMm { get; set; }

    [Range(10, 1000)]
    public int TdpWatts { get; set; }

    [MaxLength(50)]
    public string? Chipset { get; set; }
}

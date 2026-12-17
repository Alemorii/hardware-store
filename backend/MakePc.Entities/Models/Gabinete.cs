using System.ComponentModel.DataAnnotations;

namespace MakePc.Entities;

/// <summary>
/// Especificaciones técnicas de un gabinete (herencia TPT de <see cref="Producto"/>).
/// </summary>
public class Gabinete : Producto
{
    [Required]
    public FactorForma FactorFormaMaximo { get; set; }

    [Range(100, 600)]
    public int MaxLongitudGpuMm { get; set; }

    public bool IncluyeVentiladores { get; set; }
}

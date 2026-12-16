using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MakePc.Entities;

/// <summary>
/// Especificaciones técnicas de un procesador (herencia TPT de <see cref="Producto"/>).
/// </summary>
public class Procesador : Producto
{
    [Required]
    public TipoSocket Socket { get; set; }

    [Range(1, 256)]
    public int Nucleos { get; set; }

    [Range(1, 512)]
    public int Hilos { get; set; }

    [Column(TypeName = "numeric(4,2)")]
    [Range(0.1, 10.0)]
    public decimal FrecuenciaBaseGhz { get; set; }

    [Column(TypeName = "numeric(4,2)")]
    [Range(0.1, 10.0)]
    public decimal FrecuenciaBoostGhz { get; set; }

    [Range(1, 1000)]
    public int TdpWatts { get; set; }

    public bool GraficosIntegrados { get; set; }
}

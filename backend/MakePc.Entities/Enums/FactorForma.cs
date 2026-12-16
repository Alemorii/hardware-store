namespace MakePc.Entities;

/// <summary>
/// Factor de forma físico ordenado de menor a mayor (ITX &lt; MicroATX &lt; ATX &lt; EATX)
/// para validar compatibilidad entre Motherboard y Gabinete.
/// </summary>
public enum FactorForma
{
    ITX = 1,
    MicroATX = 2,
    ATX = 3,
    EATX = 4
}

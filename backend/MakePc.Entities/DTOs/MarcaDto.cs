namespace MakePc.Entities.DTOs;

/// <summary>
/// DTO de salida para exponer los datos de una marca.
/// </summary>
public class MarcaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
}

namespace MakePc.Entities.DTOs;

/// <summary>
/// DTO de salida para exponer un armado de PC con sus componentes, total y validación.
/// </summary>
public class ArmadoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? UserId { get; set; }
    public DateTime FechaCreacion { get; set; }
    public decimal Total { get; set; }
    public IReadOnlyList<ArmadoItemDto> Items { get; set; } = [];
    public ValidacionArmadoDto Validacion { get; set; } = new();
}

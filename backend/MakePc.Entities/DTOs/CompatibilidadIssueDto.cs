namespace MakePc.Entities.DTOs;

/// <summary>
/// Representa un problema o advertencia de compatibilidad detectado en un armado.
/// </summary>
public class CompatibilidadIssueDto
{
    public string Tipo { get; set; } = "error";
    public string CategoriaAfectada { get; set; } = string.Empty;
    public string Mensaje { get; set; } = string.Empty;
}

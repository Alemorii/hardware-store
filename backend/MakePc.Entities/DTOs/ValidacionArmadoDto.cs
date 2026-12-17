namespace MakePc.Entities.DTOs;

/// <summary>
/// Resultado de la validación de compatibilidad de un armado de PC.
/// </summary>
public class ValidacionArmadoDto
{
    public bool EsCompatible { get; set; }
    public int PotenciaEstimadaWatts { get; set; }
    public IReadOnlyList<CompatibilidadIssueDto> Issues { get; set; } = [];
}

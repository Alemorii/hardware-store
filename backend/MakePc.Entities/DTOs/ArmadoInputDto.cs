using System.ComponentModel.DataAnnotations;

namespace MakePc.Entities.DTOs;

/// <summary>
/// DTO de entrada para crear o renombrar un armado.
/// </summary>
public class ArmadoInputDto
{
    [Required(ErrorMessage = "El nombre del armado es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
    public string Nombre { get; set; } = "Mi PC";
}

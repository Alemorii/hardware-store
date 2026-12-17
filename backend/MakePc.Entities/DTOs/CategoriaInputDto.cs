using System.ComponentModel.DataAnnotations;

namespace MakePc.Entities.DTOs;

/// <summary>
/// DTO de entrada para crear o actualizar una categoría.
/// </summary>
public class CategoriaInputDto
{
    [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;
}

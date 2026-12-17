using System.ComponentModel.DataAnnotations;

namespace MakePc.Entities.DTOs;

/// <summary>
/// DTO de entrada para agregar o actualizar un componente dentro de un armado.
/// </summary>
public class ArmadoItemInputDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un producto válido.")]
    public int ProductoId { get; set; }

    [Range(1, 100, ErrorMessage = "La cantidad debe ser al menos 1.")]
    public int Cantidad { get; set; } = 1;
}

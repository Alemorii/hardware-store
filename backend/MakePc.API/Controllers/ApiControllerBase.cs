using MakePc.Services.Common;
using Microsoft.AspNetCore.Mvc;

namespace MakePc.API.Controllers;

/// <summary>
/// Clase base para mapear resultados de negocio a respuestas HTTP con ProblemDetails.
/// </summary>
public abstract class ApiControllerBase : ControllerBase
{
    protected ActionResult<T> FromServiceResult<T>(ServiceResult<T> result) => result.Status switch
    {
        ServiceStatus.Success => Ok(result.Data),
        ServiceStatus.NotFound => ProblemResult(StatusCodes.Status404NotFound, "Recurso no encontrado", result.ErrorMessage),
        ServiceStatus.ValidationError => ProblemResult(StatusCodes.Status400BadRequest, "Validación fallida", result.ErrorMessage),
        ServiceStatus.Conflict => ProblemResult(StatusCodes.Status409Conflict, "Conflicto de datos", result.ErrorMessage),
        _ => ProblemResult(StatusCodes.Status500InternalServerError, "Error inesperado", result.ErrorMessage)
    };

    protected ObjectResult ProblemResult(int statusCode, string title, string? detail) => StatusCode(
        statusCode,
        new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail
        });
}

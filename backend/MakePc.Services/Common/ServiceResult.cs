namespace MakePc.Services.Common;

public enum ServiceStatus
{
    Success,
    NotFound,
    ValidationError,
    Conflict
}

/// <summary>
/// Resultado estándar para operaciones de negocio que requieren distinguir validaciones, conflictos o recursos inexistentes.
/// </summary>
public record ServiceResult<T>(ServiceStatus Status, T? Data = default, string? ErrorMessage = null);

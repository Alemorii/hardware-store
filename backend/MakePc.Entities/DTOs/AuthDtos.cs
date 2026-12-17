using System.ComponentModel.DataAnnotations;

namespace MakePc.Entities.DTOs;

/// <summary>
/// Datos de entrada para registrar un nuevo usuario.
/// </summary>
public record RegisterInputDto(
    [Required(ErrorMessage = "El email es obligatorio.")]
    [EmailAddress(ErrorMessage = "El email no tiene un formato válido.")]
    string Email,

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres.")]
    string Password
);

/// <summary>
/// Datos de entrada para iniciar sesión.
/// </summary>
public record LoginInputDto(
    [Required(ErrorMessage = "El email es obligatorio.")]
    [EmailAddress(ErrorMessage = "El email no tiene un formato válido.")]
    string Email,

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    string Password
);

/// <summary>
/// Datos públicos del usuario autenticado.
/// </summary>
public record UserDto(string Id, string Email, string UserName);

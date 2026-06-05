using System.ComponentModel.DataAnnotations;

namespace MyTenants.Application.DTOs;

public class RegisterDto
{
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [MaxLength(100)]
    public string DisplayName { get; set; } = string.Empty;

    [Required(ErrorMessage = "El email es obligatorio")]
    [EmailAddress(ErrorMessage = "Email inválido")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "El slug es obligatorio")]
    [RegularExpression(@"^[a-z0-9\-]+$",
        ErrorMessage = "Solo letras minúsculas, números y guiones")]
    [MaxLength(100)]
    public string BlogSlug { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre del blog es obligatorio")]
    [MaxLength(200)]
    public string BlogName { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria")]
    [MinLength(8, ErrorMessage = "Mínimo 8 caracteres")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirma tu contraseña")]
    [Compare("Password", ErrorMessage = "Las contraseñas no coinciden")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = string.Empty;
}
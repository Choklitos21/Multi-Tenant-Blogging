using Microsoft.AspNetCore.Http;
using MyTenants.Domain.Enums;

namespace MyTenants.Application.DTOs;

public class BlogProfileDto
{
    public Guid Id { get; set; }

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "El nombre es obligatorio")]
    [System.ComponentModel.DataAnnotations.MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.MaxLength(1000)]
    public string Bio { get; set; } = string.Empty;

    public string? AvatarPath { get; set; }

    // El archivo viene del formulario, no se guarda en BD directamente
    public IFormFile? AvatarFile { get; set; }
}

public class BlogThemeDto
{
    public Guid BlogId { get; set; }
    public string BackgroundColor { get; set; } = "#ffffff";
    public string PrimaryTextColor { get; set; } = "#111827";
    public string AccentColor { get; set; } = "#3b82f6";
    public FontFamily FontFamily { get; set; } = FontFamily.Inter;
}
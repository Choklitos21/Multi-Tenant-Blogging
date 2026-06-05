using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace MyTenants.Application.DTOs;

public class PostListItemDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public bool IsPublished { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class PostFormDto
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "El título es obligatorio")]
    [MaxLength(300)]
    public string Title { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Summary { get; set; } = string.Empty;

    [Required(ErrorMessage = "El contenido es obligatorio")]
    public string Content { get; set; } = string.Empty;

    public string? CoverImagePath { get; set; }

    // Archivo de portada
    public IFormFile? CoverImageFile { get; set; }

    public bool IsPublished { get; set; }

    [Required(ErrorMessage = "Selecciona una categoría")]
    public Guid CategoryId { get; set; }

    public Guid BlogId { get; set; }
    public List<CategoryDto> AvailableCategories { get; set; } = new();
}
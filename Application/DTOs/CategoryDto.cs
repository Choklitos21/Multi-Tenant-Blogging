using System.ComponentModel.DataAnnotations;

namespace MyTenants.Application.DTOs;

public class CategoryDto
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;
    public Guid BlogId { get; set; }
    public int PostCount { get; set; }
}
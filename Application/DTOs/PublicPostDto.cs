namespace MyTenants.Application.DTOs;

public class PublicPostDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty; // Markdown crudo
    public string ContentHtml { get; set; } = string.Empty; // HTML renderizado
    public string? CoverImagePath { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
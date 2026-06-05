using MyTenants.Domain.Enums;

namespace MyTenants.Domain.Entities;

public class BlogTheme
{
    public Guid Id { get; set; }
    public string BackgroundColor { get; set; } = "#ffffff";
    public string PrimaryTextColor { get; set; } = "#111827";
    public string AccentColor { get; set; } = "#3b82f6";
    public FontFamily FontFamily { get; set; } = FontFamily.Inter;

    // Relación con Blog
    public Guid BlogId { get; set; }
    public Blog Blog { get; set; } = null!;
}
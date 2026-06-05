namespace MyTenants.Application.DTOs;

public class PlatformStatsDto
{
    public int TotalBlogs { get; set; }
    public int TotalUsers { get; set; }
    public int TotalPosts { get; set; }
    public int ActiveBlogs { get; set; }
    public int SuspendedBlogs { get; set; }
}

public class AdminBlogListItemDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string OwnerEmail { get; set; } = string.Empty;
    public string OwnerDisplayName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int PostCount { get; set; }
    public DateTime CreatedAt { get; set; }
}
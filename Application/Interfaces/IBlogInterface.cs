using MyTenants.Application.DTOs;

namespace MyTenants.Application.Interfaces;

public interface IBlogService
{
    Task<List<BlogProfileDto>> GetBlogsByOwnerAsync(string ownerId);
    Task<BlogProfileDto?> GetBlogByIdAsync(Guid blogId, string ownerId);
    Task<BlogThemeDto?> GetThemeAsync(Guid blogId, string ownerId);
    Task<(bool Success, string? Error)> UpdateProfileAsync(
        Guid blogId, string ownerId, BlogProfileDto dto);
    Task<bool> UpdateThemeAsync(BlogThemeDto dto, string ownerId);
}
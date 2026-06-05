using MyTenants.Application.DTOs;

namespace MyTenants.Application.Interfaces;

public interface IPostService
{
    Task<List<PostListItemDto>> GetPostsAsync(Guid blogId, string ownerId);
    Task<PostFormDto?> GetForEditAsync(Guid postId, Guid blogId, string ownerId);
    Task<(bool Success, string? Error)> CreateAsync(PostFormDto dto, string ownerId);
    Task<(bool Success, string? Error)> UpdateAsync(PostFormDto dto, string ownerId);
    Task<(bool Success, string? Error)> DeleteAsync(Guid postId, Guid blogId, string ownerId);
    Task<(bool Success, string? Error)> TogglePublishAsync(Guid postId, Guid blogId, string ownerId);
}
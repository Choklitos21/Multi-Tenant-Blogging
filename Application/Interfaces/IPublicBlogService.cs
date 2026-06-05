using MyTenants.Application.DTOs;

namespace MyTenants.Application.Interfaces;

public interface IPublicBlogService
{
    Task<List<PostListItemDto>> GetPublishedPostsAsync(Guid blogId);
    Task<PublicPostDto?> GetPublishedPostBySlugAsync(Guid blogId, string slug);
}
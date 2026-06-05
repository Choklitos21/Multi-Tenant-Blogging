using MyTenants.Application.DTOs;

namespace MyTenants.Application.Interfaces;

public interface IAdminService
{
    Task<PlatformStatsDto> GetStatsAsync();
    Task<List<AdminBlogListItemDto>> GetAllBlogsAsync();
    Task<bool> SuspendBlogAsync(Guid blogId);
    Task<bool> ReactivateBlogAsync(Guid blogId);
    Task<bool> DeleteBlogAsync(Guid blogId);
}
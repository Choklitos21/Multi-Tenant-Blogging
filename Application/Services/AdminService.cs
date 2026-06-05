using Microsoft.EntityFrameworkCore;
using MyTenants.Application.DTOs;
using MyTenants.Application.Interfaces;
using MyTenants.Infrastructure.Data;

namespace MyTenants.Application.Services;

public class AdminService : IAdminService
{
    private readonly AppDbContext _context;

    public AdminService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PlatformStatsDto> GetStatsAsync()
    {
        return new PlatformStatsDto
        {
            TotalBlogs = await _context.Blogs.CountAsync(),
            TotalUsers = await _context.Users.CountAsync(),
            TotalPosts = await _context.Posts.CountAsync(),
            ActiveBlogs = await _context.Blogs.CountAsync(b => b.IsActive),
            SuspendedBlogs = await _context.Blogs.CountAsync(b => !b.IsActive)
        };
    }

    public async Task<List<AdminBlogListItemDto>> GetAllBlogsAsync()
    {
        return await _context.Blogs
            .Include(b => b.Owner)
            .Select(b => new AdminBlogListItemDto
            {
                Id = b.Id,
                Name = b.Name,
                Slug = b.Slug,
                OwnerEmail = b.Owner.Email ?? string.Empty,
                OwnerDisplayName = b.Owner.DisplayName,
                IsActive = b.IsActive,
                PostCount = b.Posts.Count,
                CreatedAt = b.CreatedAt
            })
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> SuspendBlogAsync(Guid blogId)
    {
        var blog = await _context.Blogs.FindAsync(blogId);
        if (blog is null) return false;

        blog.IsActive = false;
        blog.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ReactivateBlogAsync(Guid blogId)
    {
        var blog = await _context.Blogs.FindAsync(blogId);
        if (blog is null) return false;

        blog.IsActive = true;
        blog.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteBlogAsync(Guid blogId)
    {
        var blog = await _context.Blogs.FindAsync(blogId);
        if (blog is null) return false;

        _context.Blogs.Remove(blog);
        await _context.SaveChangesAsync();
        return true;
    }
}
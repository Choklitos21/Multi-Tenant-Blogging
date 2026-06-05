using Microsoft.EntityFrameworkCore;
using MyTenants.Application.DTOs;
using MyTenants.Application.Interfaces;
using MyTenants.Infrastructure.Data;
using MyTenants.Infrastructure.Storage;

namespace MyTenants.Application.Services;

public class BlogService : IBlogService
{
    private readonly AppDbContext _context;
    private readonly IStorageService _storage;

    public BlogService(AppDbContext context, IStorageService storage)
    {
        _context = context;
        _storage = storage;
    }

    public async Task<List<BlogProfileDto>> GetBlogsByOwnerAsync(string ownerId)
    {
        return await _context.Blogs
            .Where(b => b.OwnerId == ownerId)
            .Select(b => new BlogProfileDto
            {
                Id = b.Id,
                Name = b.Name,
                Slug = b.Slug,
                Bio = b.Bio,
                AvatarPath = b.AvatarPath
            })
            .ToListAsync();
    }

    public async Task<BlogProfileDto?> GetBlogByIdAsync(Guid blogId, string ownerId)
    {
        return await _context.Blogs
            .Where(b => b.Id == blogId && b.OwnerId == ownerId)
            .Select(b => new BlogProfileDto
            {
                Id = b.Id,
                Name = b.Name,
                Slug = b.Slug,
                Bio = b.Bio,
                AvatarPath = b.AvatarPath
            })
            .FirstOrDefaultAsync();
    }

    public async Task<BlogThemeDto?> GetThemeAsync(Guid blogId, string ownerId)
    {
        var blog = await _context.Blogs
            .Include(b => b.Theme)
            .FirstOrDefaultAsync(b => b.Id == blogId && b.OwnerId == ownerId);

        if (blog?.Theme is null) return null;

        return new BlogThemeDto
        {
            BlogId = blog.Id,
            BackgroundColor = blog.Theme.BackgroundColor,
            PrimaryTextColor = blog.Theme.PrimaryTextColor,
            AccentColor = blog.Theme.AccentColor,
            FontFamily = blog.Theme.FontFamily
        };
    }

    public async Task<(bool Success, string? Error)> UpdateProfileAsync(
        Guid blogId, string ownerId, BlogProfileDto dto)
    {
        var blog = await _context.Blogs
            .FirstOrDefaultAsync(b => b.Id == blogId && b.OwnerId == ownerId);

        if (blog is null) return (false, "Blog no encontrado");

        // Procesar avatar si se subió uno nuevo
        if (dto.AvatarFile is not null)
        {
            var (valid, error) = ImageValidator.Validate(dto.AvatarFile);
            if (!valid) return (false, error);

            // Borrar el avatar anterior si existe
            if (blog.AvatarPath is not null)
                await _storage.DeleteFileAsync(blog.AvatarPath);

            blog.AvatarPath = await _storage.SaveFileAsync(dto.AvatarFile, "avatars");
        }

        blog.Name = dto.Name;
        blog.Bio = dto.Bio;
        blog.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<bool> UpdateThemeAsync(BlogThemeDto dto, string ownerId)
    {
        var blog = await _context.Blogs
            .Include(b => b.Theme)
            .FirstOrDefaultAsync(b => b.Id == dto.BlogId && b.OwnerId == ownerId);

        if (blog?.Theme is null) return false;

        blog.Theme.BackgroundColor = dto.BackgroundColor;
        blog.Theme.PrimaryTextColor = dto.PrimaryTextColor;
        blog.Theme.AccentColor = dto.AccentColor;
        blog.Theme.FontFamily = dto.FontFamily;

        await _context.SaveChangesAsync();
        return true;
    }
}
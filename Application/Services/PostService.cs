using Microsoft.EntityFrameworkCore;
using MyTenants.Application.DTOs;
using MyTenants.Application.Interfaces;
using MyTenants.Domain.Entities;
using MyTenants.Infrastructure.Data;
using MyTenants.Infrastructure.Storage;

namespace MyTenants.Application.Services;

public class PostService : IPostService
{
    private readonly AppDbContext _context;
    private readonly IStorageService _storage;

    public PostService(AppDbContext context, IStorageService storage)
    {
        _context = context;
        _storage = storage;
    }

    private async Task<bool> BlogBelongsToUserAsync(Guid blogId, string ownerId) =>
        await _context.Blogs.AnyAsync(b => b.Id == blogId && b.OwnerId == ownerId);

    public async Task<List<PostListItemDto>> GetPostsAsync(Guid blogId, string ownerId)
    {
        if (!await BlogBelongsToUserAsync(blogId, ownerId))
            return new List<PostListItemDto>();

        return await _context.Posts
            .Where(p => p.BlogId == blogId)
            .Select(p => new PostListItemDto
            {
                Id = p.Id,
                Title = p.Title,
                Slug = p.Slug,
                CategoryName = p.Category.Name,
                IsPublished = p.IsPublished,
                UpdatedAt = p.UpdatedAt
            })
            .OrderByDescending(p => p.UpdatedAt)
            .ToListAsync();
    }

    public async Task<PostFormDto?> GetForEditAsync(Guid postId, Guid blogId, string ownerId)
    {
        if (!await BlogBelongsToUserAsync(blogId, ownerId))
            return null;

        return await _context.Posts
            .Where(p => p.Id == postId && p.BlogId == blogId)
            .Select(p => new PostFormDto
            {
                Id = p.Id,
                Title = p.Title,
                Slug = p.Slug,
                Summary = p.Summary,
                Content = p.Content,
                CoverImagePath = p.CoverImagePath,
                IsPublished = p.IsPublished,
                CategoryId = p.CategoryId,
                BlogId = p.BlogId
            })
            .FirstOrDefaultAsync();
    }

    public async Task<(bool Success, string? Error)> CreateAsync(PostFormDto dto, string ownerId)
    {
        if (!await BlogBelongsToUserAsync(dto.BlogId, ownerId))
            return (false, "No tienes permiso sobre este blog");

        string? coverPath = null;

        if (dto.CoverImageFile is not null)
        {
            var (valid, error) = ImageValidator.Validate(dto.CoverImageFile);
            if (!valid) return (false, error);
            coverPath = await _storage.SaveFileAsync(dto.CoverImageFile, "covers");
        }

        var slug = await GenerateUniqueSlugAsync(dto.Title, dto.BlogId);

        _context.Posts.Add(new Post
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Slug = slug,
            Summary = dto.Summary,
            Content = dto.Content,
            CoverImagePath = coverPath,
            IsPublished = dto.IsPublished,
            CategoryId = dto.CategoryId,
            BlogId = dto.BlogId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(PostFormDto dto, string ownerId)
    {
        if (!await BlogBelongsToUserAsync(dto.BlogId, ownerId))
            return (false, "No tienes permiso sobre este blog");

        var post = await _context.Posts
            .FirstOrDefaultAsync(p => p.Id == dto.Id && p.BlogId == dto.BlogId);

        if (post is null) return (false, "Post no encontrado");

        if (dto.CoverImageFile is not null)
        {
            var (valid, error) = ImageValidator.Validate(dto.CoverImageFile);
            if (!valid) return (false, error);

            if (post.CoverImagePath is not null)
                await _storage.DeleteFileAsync(post.CoverImagePath);

            post.CoverImagePath = await _storage.SaveFileAsync(dto.CoverImageFile, "covers");
        }

        post.Title = dto.Title;
        post.Summary = dto.Summary;
        post.Content = dto.Content;
        post.IsPublished = dto.IsPublished;
        post.CategoryId = dto.CategoryId;
        post.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(
        Guid postId, Guid blogId, string ownerId)
    {
        if (!await BlogBelongsToUserAsync(blogId, ownerId))
            return (false, "No tienes permiso sobre este blog");

        var post = await _context.Posts
            .FirstOrDefaultAsync(p => p.Id == postId && p.BlogId == blogId);

        if (post is null) return (false, "Post no encontrado");

        if (post.CoverImagePath is not null)
            await _storage.DeleteFileAsync(post.CoverImagePath);

        _context.Posts.Remove(post);
        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> TogglePublishAsync(
        Guid postId, Guid blogId, string ownerId)
    {
        if (!await BlogBelongsToUserAsync(blogId, ownerId))
            return (false, "No tienes permiso sobre este blog");

        var post = await _context.Posts
            .FirstOrDefaultAsync(p => p.Id == postId && p.BlogId == blogId);

        if (post is null) return (false, "Post no encontrado");

        post.IsPublished = !post.IsPublished;
        post.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return (true, null);
    }

    private async Task<string> GenerateUniqueSlugAsync(string title, Guid blogId)
    {
        var baseSlug = SlugService.Generate(title);
        var slug = baseSlug;
        var counter = 1;

        while (await _context.Posts.AnyAsync(p => p.BlogId == blogId && p.Slug == slug))
        {
            slug = $"{baseSlug}-{counter}";
            counter++;
        }

        return slug;
    }
}
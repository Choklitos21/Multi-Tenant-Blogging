using Markdig;
using Microsoft.EntityFrameworkCore;
using MyTenants.Application.DTOs;
using MyTenants.Application.Interfaces;
using MyTenants.Infrastructure.Data;

namespace MyTenants.Application.Services;

public class PublicBlogService : IPublicBlogService
{
    private readonly AppDbContext _context;
    private readonly MarkdownPipeline _pipeline;

    public PublicBlogService(AppDbContext context)
    {
        _context = context;

        // Configuramos el pipeline de Markdig una sola vez
        _pipeline = new MarkdownPipelineBuilder()
            .UseAdvancedExtensions()
            .Build();
    }

    public async Task<List<PostListItemDto>> GetPublishedPostsAsync(Guid blogId)
    {
        return await _context.Posts
            .Where(p => p.BlogId == blogId && p.IsPublished)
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

    public async Task<PublicPostDto?> GetPublishedPostBySlugAsync(Guid blogId, string slug)
    {
        var post = await _context.Posts
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p =>
                p.BlogId == blogId &&
                p.Slug == slug &&
                p.IsPublished);

        if (post is null) return null;

        return new PublicPostDto
        {
            Id = post.Id,
            Title = post.Title,
            Slug = post.Slug,
            Summary = post.Summary,
            Content = post.Content,
            ContentHtml = Markdown.ToHtml(post.Content, _pipeline),
            CoverImagePath = post.CoverImagePath,
            CategoryName = post.Category.Name,
            CreatedAt = post.CreatedAt
        };
    }
}
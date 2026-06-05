using Microsoft.EntityFrameworkCore;
using MyTenants.Application.DTOs;
using MyTenants.Application.Interfaces;
using MyTenants.Domain.Entities;
using MyTenants.Infrastructure.Data;

namespace MyTenants.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _context;

    public CategoryService(AppDbContext context)
    {
        _context = context;
    }

    private async Task<bool> BlogBelongsToUserAsync(Guid blogId, string ownerId) =>
        await _context.Blogs.AnyAsync(b => b.Id == blogId && b.OwnerId == ownerId);

    public async Task<List<CategoryDto>> GetCategoriesAsync(Guid blogId, string ownerId)
    {
        if (!await BlogBelongsToUserAsync(blogId, ownerId))
            return new List<CategoryDto>();

        return await _context.Categories
            .Where(c => c.BlogId == blogId)
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Slug = c.Slug,
                BlogId = c.BlogId,
                PostCount = c.Posts.Count
            })
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<CategoryDto?> GetByIdAsync(Guid categoryId, Guid blogId, string ownerId)
    {
        if (!await BlogBelongsToUserAsync(blogId, ownerId))
            return null;

        return await _context.Categories
            .Where(c => c.Id == categoryId && c.BlogId == blogId)
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Slug = c.Slug,
                BlogId = c.BlogId
            })
            .FirstOrDefaultAsync();
    }

    public async Task<(bool Success, string? Error)> CreateAsync(CategoryDto dto, string ownerId)
    {
        if (!await BlogBelongsToUserAsync(dto.BlogId, ownerId))
            return (false, "No tienes permiso sobre este blog");

        var slug = SlugService.Generate(dto.Name);

        var slugExists = await _context.Categories
            .AnyAsync(c => c.BlogId == dto.BlogId && c.Slug == slug);

        if (slugExists)
            return (false, "Ya existe una categoría con ese nombre");

        _context.Categories.Add(new Category
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Slug = slug,
            BlogId = dto.BlogId
        });

        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(CategoryDto dto, string ownerId)
    {
        if (!await BlogBelongsToUserAsync(dto.BlogId, ownerId))
            return (false, "No tienes permiso sobre este blog");

        var category = await _context.Categories
            .FirstOrDefaultAsync(c => c.Id == dto.Id && c.BlogId == dto.BlogId);

        if (category is null)
            return (false, "Categoría no encontrada");

        var slug = SlugService.Generate(dto.Name);

        var slugExists = await _context.Categories
            .AnyAsync(c => c.BlogId == dto.BlogId && c.Slug == slug && c.Id != dto.Id);

        if (slugExists)
            return (false, "Ya existe una categoría con ese nombre");

        category.Name = dto.Name;
        category.Slug = slug;

        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(
        Guid categoryId, Guid blogId, string ownerId)
    {
        if (!await BlogBelongsToUserAsync(blogId, ownerId))
            return (false, "No tienes permiso sobre este blog");

        var category = await _context.Categories
            .Include(c => c.Posts)
            .FirstOrDefaultAsync(c => c.Id == categoryId && c.BlogId == blogId);

        if (category is null)
            return (false, "Categoría no encontrada");

        if (category.Posts.Any())
            return (false, "No puedes eliminar una categoría que tiene posts asignados");

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
        return (true, null);
    }
}
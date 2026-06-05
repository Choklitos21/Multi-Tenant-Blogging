using MyTenants.Application.DTOs;

namespace MyTenants.Application.Interfaces;

public interface ICategoryService
{
    Task<List<CategoryDto>> GetCategoriesAsync(Guid blogId, string ownerId);
    Task<CategoryDto?> GetByIdAsync(Guid categoryId, Guid blogId, string ownerId);
    Task<(bool Success, string? Error)> CreateAsync(CategoryDto dto, string ownerId);
    Task<(bool Success, string? Error)> UpdateAsync(CategoryDto dto, string ownerId);
    Task<(bool Success, string? Error)> DeleteAsync(Guid categoryId, Guid blogId, string ownerId);
}
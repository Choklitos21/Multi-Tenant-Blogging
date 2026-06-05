using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyTenants.Application.DTOs;
using MyTenants.Application.Interfaces;
using MyTenants.Domain.Entities;
using MyTenants.Infrastructure.Data;

namespace MyTenants.Application.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly AppDbContext _context;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        AppDbContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _context = context;
    }

    public async Task<bool> IsSlugAvailableAsync(string slug)
    {
        return !await _context.Blogs.AnyAsync(b => b.Slug == slug.ToLower());
    }

    public async Task<(bool Success, IEnumerable<string> Errors)> RegisterAsync(RegisterDto dto)
    {
        // Verificar slug único antes de crear nada
        if (!await IsSlugAvailableAsync(dto.BlogSlug))
            return (false, new[] { "Ese slug ya está en uso. Elige otro." });

        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            DisplayName = dto.DisplayName,
            CreatedAt = DateTime.UtcNow
        };

        // Usamos transacción: usuario + blog se crean juntos o no se crea nada
        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
                return (false, result.Errors.Select(e => e.Description));

            await _userManager.AddToRoleAsync(user, "Blogger");

            var blog = new Blog
            {
                Id = Guid.NewGuid(),
                Slug = dto.BlogSlug.ToLower(),
                Name = dto.BlogName,
                Bio = string.Empty,
                OwnerId = user.Id,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Theme = new BlogTheme
                {
                    Id = Guid.NewGuid()
                    // Los valores por defecto vienen de la entidad
                }
            };

            _context.Blogs.Add(blog);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            await _signInManager.SignInAsync(user, isPersistent: false);

            return (true, Enumerable.Empty<string>());
        }
        catch
        {
            await transaction.RollbackAsync();
            return (false, new[] { "Error interno. Intenta de nuevo." });
        }
    }

    public async Task<bool> LoginAsync(LoginDto dto)
    {
        var result = await _signInManager.PasswordSignInAsync(
            dto.Email,
            dto.Password,
            dto.RememberMe,
            lockoutOnFailure: false);

        return result.Succeeded;
    }

    public async Task LogoutAsync()
    {
        await _signInManager.SignOutAsync();
    }
}
using Microsoft.AspNetCore.Identity;
using MyTenants.Application.DTOs;

namespace MyTenants.Application.Interfaces;

public interface IAuthService
{
    Task<(bool Success, IEnumerable<string> Errors)> RegisterAsync(RegisterDto dto);
    Task<bool> LoginAsync(LoginDto dto);
    Task LogoutAsync();
    Task<bool> IsSlugAvailableAsync(string slug);
}
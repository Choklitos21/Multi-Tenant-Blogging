using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyTenants.Application.DTOs;
using MyTenants.Application.Interfaces;

namespace MyTenants.Controllers;

public class AuthController : Controller
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpGet]
    public IActionResult Register() =>
        User.Identity?.IsAuthenticated == true ? RedirectToDashboard() : View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        var (success, errors) = await _authService.RegisterAsync(dto);

        if (!success)
        {
            foreach (var error in errors)
                ModelState.AddModelError(string.Empty, error);
            return View(dto);
        }

        return RedirectToDashboard();
    }

    [HttpGet]
    public IActionResult Login() =>
        User.Identity?.IsAuthenticated == true ? RedirectToDashboard() : View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        var success = await _authService.LoginAsync(dto);

        if (!success)
        {
            ModelState.AddModelError(string.Empty, "Email o contraseña incorrectos");
            return View(dto);
        }

        return RedirectToDashboard();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await _authService.LogoutAsync();
        return RedirectToAction("Login");
    }

    public IActionResult AccessDenied() => View();

    private IActionResult RedirectToDashboard()
    {
        if (User.IsInRole("SuperAdmin"))
            return RedirectToAction("Index", "Admin", new { area = "" });

        return RedirectToAction("Index", "Dashboard", new { area = "" });
    }
}
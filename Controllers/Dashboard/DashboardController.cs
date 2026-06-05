using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MyTenants.Application.DTOs;
using MyTenants.Application.Interfaces;
using MyTenants.Domain.Entities;

namespace MyTenants.Controllers.Dashboard;

[Authorize(Roles = "Blogger")]
[Route("dashboard")]
public class DashboardController : Controller
{
    private readonly IBlogService _blogService;
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardController(IBlogService blogService, UserManager<ApplicationUser> userManager)
    {
        _blogService = blogService;
        _userManager = userManager;
    }

    // GET /dashboard
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User)!;
        var blogs = await _blogService.GetBlogsByOwnerAsync(userId);
        return View(blogs);
    }

    // GET /dashboard/blog/{blogId}/profile
    [HttpGet("blog/{blogId:guid}/profile")]
    public async Task<IActionResult> EditProfile(Guid blogId)
    {
        var userId = _userManager.GetUserId(User)!;
        var blog = await _blogService.GetBlogByIdAsync(blogId, userId);

        if (blog is null) return Forbid();

        return View(blog);
    }

    // POST /dashboard/blog/{blogId}/profile
    [HttpPost("blog/{blogId:guid}/profile")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProfile(Guid blogId, BlogProfileDto dto)
    {
        var userId = _userManager.GetUserId(User)!;

        if (!ModelState.IsValid)
            return View("~/Views/Dashboard/EditProfile.cshtml", dto);

        var (success, error) = await _blogService.UpdateProfileAsync(blogId, userId, dto);

        if (!success)
        {
            ModelState.AddModelError(string.Empty, error!);
            return View("~/Views/Dashboard/EditProfile.cshtml", dto);
        }

        TempData["Success"] = "Perfil actualizado correctamente";
        return RedirectToAction(nameof(EditProfile), new { blogId });
    }

    // GET /dashboard/blog/{blogId}/theme
    [HttpGet("blog/{blogId:guid}/theme")]
    public async Task<IActionResult> EditTheme(Guid blogId)
    {
        var userId = _userManager.GetUserId(User)!;
        var theme = await _blogService.GetThemeAsync(blogId, userId);

        if (theme is null) return Forbid();

        return View(theme);
    }

    // POST /dashboard/blog/{blogId}/theme
    [HttpPost("blog/{blogId:guid}/theme")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditTheme(Guid blogId, BlogThemeDto dto)
    {
        var userId = _userManager.GetUserId(User)!;
        dto.BlogId = blogId;

        if (!ModelState.IsValid)
            return View(dto);

        var success = await _blogService.UpdateThemeAsync(dto, userId);

        if (!success) return Forbid();

        TempData["Success"] = "Tema actualizado correctamente";
        return RedirectToAction(nameof(EditTheme), new { blogId });
    }
    
    // GET /dashboard/blog/{blogId}
    [HttpGet("blog/{blogId:guid}")]
    public async Task<IActionResult> BlogHub(Guid blogId)
    {
        var userId = _userManager.GetUserId(User)!;
        var blog = await _blogService.GetBlogByIdAsync(blogId, userId);

        if (blog is null) return Forbid();

        ViewBag.BlogId = blogId;
        return View(blog);
    }
}
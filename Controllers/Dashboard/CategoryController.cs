using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MyTenants.Application.DTOs;
using MyTenants.Application.Interfaces;
using MyTenants.Domain.Entities;

namespace MyTenants.Controllers.Dashboard;

[Authorize(Roles = "Blogger")]
[Route("dashboard/blog/{blogId:guid}/categories")]
public class CategoryController : Controller
{
    private readonly ICategoryService _categoryService;
    private readonly UserManager<ApplicationUser> _userManager;

    public CategoryController(
        ICategoryService categoryService,
        UserManager<ApplicationUser> userManager)
    {
        _categoryService = categoryService;
        _userManager = userManager;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(Guid blogId)
    {
        var userId = _userManager.GetUserId(User)!;
        var categories = await _categoryService.GetCategoriesAsync(blogId, userId);
        ViewBag.BlogId = blogId;
        return View("~/Views/Dashboard/Categories/Index.cshtml", categories);
    }

    [HttpGet("create")]
    public IActionResult Create(Guid blogId)
    {
        ViewBag.BlogId = blogId;
        return View("~/Views/Dashboard/Categories/Create.cshtml", new CategoryDto { BlogId = blogId });

    }

    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Guid blogId, CategoryDto dto)
    {
        var userId = _userManager.GetUserId(User)!;
        dto.BlogId = blogId;

        if (!ModelState.IsValid)
        {
            ViewBag.BlogId = blogId;
            return View("~/Views/Dashboard/Categories/Create.cshtml", dto);
        }

        var (success, error) = await _categoryService.CreateAsync(dto, userId);

        if (!success)
        {
            ModelState.AddModelError(string.Empty, error!);
            ViewBag.BlogId = blogId;
            return View("~/Views/Dashboard/Categories/Create.cshtml", dto);
        }

        TempData["Success"] = "Categoría creada correctamente";
        return RedirectToAction(nameof(Index), new { blogId });
    }

    [HttpGet("{categoryId:guid}/edit")]
    public async Task<IActionResult> Edit(Guid blogId, Guid categoryId)
    {
        var userId = _userManager.GetUserId(User)!;
        var category = await _categoryService.GetByIdAsync(categoryId, blogId, userId);

        if (category is null) return Forbid();

        ViewBag.BlogId = blogId;
        return View("~/Views/Dashboard/Categories/Edit.cshtml", category);
    }

    [HttpPost("{categoryId:guid}/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid blogId, Guid categoryId, CategoryDto dto)
    {
        var userId = _userManager.GetUserId(User)!;
        dto.BlogId = blogId;
        dto.Id = categoryId;

        if (!ModelState.IsValid)
        {
            ViewBag.BlogId = blogId;
            return View("~/Views/Dashboard/Categories/Edit.cshtml", dto);
        }

        var (success, error) = await _categoryService.UpdateAsync(dto, userId);

        if (!success)
        {
            ModelState.AddModelError(string.Empty, error!);
            ViewBag.BlogId = blogId;
            return View("~/Views/Dashboard/Categories/Edit.cshtml", dto);
        }

        TempData["Success"] = "Categoría actualizada correctamente";
        return RedirectToAction(nameof(Index), new { blogId });
    }

    [HttpPost("{categoryId:guid}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid blogId, Guid categoryId)
    {
        var userId = _userManager.GetUserId(User)!;
        var (success, error) = await _categoryService.DeleteAsync(categoryId, blogId, userId);

        TempData[success ? "Success" : "Error"] = success
            ? "Categoría eliminada"
            : error;

        return RedirectToAction(nameof(Index), new { blogId });
    }
}
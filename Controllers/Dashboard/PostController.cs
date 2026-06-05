using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MyTenants.Application.DTOs;
using MyTenants.Application.Interfaces;
using MyTenants.Domain.Entities;

namespace MyTenants.Controllers.Dashboard;

[Authorize(Roles = "Blogger")]
[Route("dashboard/blog/{blogId:guid}/posts")]
public class PostController : Controller
{
    private readonly IPostService _postService;
    private readonly ICategoryService _categoryService;
    private readonly UserManager<ApplicationUser> _userManager;

    public PostController(
        IPostService postService,
        ICategoryService categoryService,
        UserManager<ApplicationUser> userManager)
    {
        _postService = postService;
        _categoryService = categoryService;
        _userManager = userManager;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(Guid blogId)
    {
        var userId = _userManager.GetUserId(User)!;
        var posts = await _postService.GetPostsAsync(blogId, userId);
        ViewBag.BlogId = blogId;
        return View("~/Views/Dashboard/Posts/Index.cshtml", posts);
    }

    [HttpGet("create")]
    public async Task<IActionResult> Create(Guid blogId)
    {
        var userId = _userManager.GetUserId(User)!;
        var categories = await _categoryService.GetCategoriesAsync(blogId, userId);

        ViewBag.BlogId = blogId;
        return View("~/Views/Dashboard/Posts/Create.cshtml", new PostFormDto
        {
            BlogId = blogId,
            AvailableCategories = categories
        });
    }

    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Guid blogId, PostFormDto dto)
    {
        var userId = _userManager.GetUserId(User)!;
        dto.BlogId = blogId;

        if (!ModelState.IsValid)
        {
            dto.AvailableCategories = await _categoryService.GetCategoriesAsync(blogId, userId);
            ViewBag.BlogId = blogId;
            return View("~/Views/Dashboard/Posts/Create.cshtml", dto);
        }

        var (success, error) = await _postService.CreateAsync(dto, userId);

        if (!success)
        {
            ModelState.AddModelError(string.Empty, error!);
            dto.AvailableCategories = await _categoryService.GetCategoriesAsync(blogId, userId);
            ViewBag.BlogId = blogId;
            return View("~/Views/Dashboard/Posts/Create.cshtml", dto);
        }

        TempData["Success"] = "Post creado correctamente";
        return RedirectToAction(nameof(Index), new { blogId });
    }

    [HttpGet("{postId:guid}/edit")]
    public async Task<IActionResult> Edit(Guid blogId, Guid postId)
    {
        var userId = _userManager.GetUserId(User)!;
        var post = await _postService.GetForEditAsync(postId, blogId, userId);

        if (post is null) return Forbid();

        post.AvailableCategories = await _categoryService.GetCategoriesAsync(blogId, userId);
        ViewBag.BlogId = blogId;
        return View("~/Views/Dashboard/Posts/Edit.cshtml", post);
    }

    [HttpPost("{postId:guid}/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid blogId, Guid postId, PostFormDto dto)
    {
        var userId = _userManager.GetUserId(User)!;
        dto.BlogId = blogId;
        dto.Id = postId;

        if (!ModelState.IsValid)
        {
            dto.AvailableCategories = await _categoryService.GetCategoriesAsync(blogId, userId);
            ViewBag.BlogId = blogId;
            return View("~/Views/Dashboard/Posts/Edit.cshtml", dto);
        }

        var (success, error) = await _postService.UpdateAsync(dto, userId);

        if (!success)
        {
            ModelState.AddModelError(string.Empty, error!);
            dto.AvailableCategories = await _categoryService.GetCategoriesAsync(blogId, userId);
            ViewBag.BlogId = blogId;
            return View("~/Views/Dashboard/Posts/Edit.cshtml", dto);
        }

        TempData["Success"] = "Post actualizado correctamente";
        return RedirectToAction(nameof(Index), new { blogId });
    }

    [HttpPost("{postId:guid}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid blogId, Guid postId)
    {
        var userId = _userManager.GetUserId(User)!;
        var (success, error) = await _postService.DeleteAsync(postId, blogId, userId);

        TempData[success ? "Success" : "Error"] = success ? "Post eliminado" : error;
        return RedirectToAction(nameof(Index), new { blogId });
    }

    [HttpPost("{postId:guid}/toggle-publish")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TogglePublish(Guid blogId, Guid postId)
    {
        var userId = _userManager.GetUserId(User)!;
        await _postService.TogglePublishAsync(postId, blogId, userId);
        return RedirectToAction(nameof(Index), new { blogId });
    }
}
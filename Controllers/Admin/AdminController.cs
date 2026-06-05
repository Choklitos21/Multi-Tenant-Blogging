using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyTenants.Application.Interfaces;

namespace MyTenants.Controllers.Admin;

[Authorize(Roles = "SuperAdmin")]
[Route("admin")]
public class AdminController : Controller
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    // GET /admin
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var stats = await _adminService.GetStatsAsync();
        return View("~/Views/Admin/Index.cshtml", stats);
    }

    // GET /admin/blogs
    [HttpGet("blogs")]
    public async Task<IActionResult> Blogs()
    {
        var blogs = await _adminService.GetAllBlogsAsync();
        return View("~/Views/Admin/Blogs.cshtml", blogs);
    }

    // POST /admin/blogs/{blogId}/suspend
    [HttpPost("blogs/{blogId:guid}/suspend")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Suspend(Guid blogId)
    {
        await _adminService.SuspendBlogAsync(blogId);
        TempData["Success"] = "Blog suspendido";
        return RedirectToAction(nameof(Blogs));
    }

    // POST /admin/blogs/{blogId}/reactivate
    [HttpPost("blogs/{blogId:guid}/reactivate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reactivate(Guid blogId)
    {
        await _adminService.ReactivateBlogAsync(blogId);
        TempData["Success"] = "Blog reactivado";
        return RedirectToAction(nameof(Blogs));
    }

    // POST /admin/blogs/{blogId}/delete
    [HttpPost("blogs/{blogId:guid}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid blogId)
    {
        await _adminService.DeleteBlogAsync(blogId);
        TempData["Success"] = "Blog eliminado";
        return RedirectToAction(nameof(Blogs));
    }
}
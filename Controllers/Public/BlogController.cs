using Microsoft.AspNetCore.Mvc;
using MyTenants.Application.Interfaces;
using MyTenants.Infrastructure.MultiTenancy;

namespace MyTenants.Controllers.Public;

[Route("blog/{slug}")]
public class BlogController : Controller
{
    private readonly IPublicBlogService _publicBlogService;
    private readonly TenantContext _tenantContext;

    public BlogController(
        IPublicBlogService publicBlogService,
        TenantContext tenantContext)
    {
        _publicBlogService = publicBlogService;
        _tenantContext = tenantContext;
    }

    // GET /blog/{slug}
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        if (!_tenantContext.HasTenant)
            return NotFound();

        var blog = _tenantContext.Blog!;
        var posts = await _publicBlogService.GetPublishedPostsAsync(blog.Id);

        ViewBag.Blog = blog;
        return View(posts);
    }

    // GET /blog/{slug}/post/{postSlug}
    [HttpGet("post/{postSlug}")]
    public async Task<IActionResult> Post(string postSlug)
    {
        if (!_tenantContext.HasTenant)
            return NotFound();

        var blog = _tenantContext.Blog!;
        var post = await _publicBlogService.GetPublishedPostBySlugAsync(blog.Id, postSlug);

        if (post is null) return NotFound();

        ViewBag.Blog = blog;
        return View(post);
    }
}
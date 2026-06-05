using Microsoft.EntityFrameworkCore;
using MyTenants.Infrastructure.Data;
using MyTenants.Infrastructure.MultiTenancy;

namespace MyTenants.Middleware;

public class TenantMiddleware
{
    private readonly RequestDelegate _next;

    public TenantMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        ITenantResolver resolver,
        TenantContext tenantContext,
        AppDbContext db)
    {
        var slug = resolver.ResolveTenantSlug(context);

        if (slug is not null)
        {
            var blog = await db.Blogs
                .Include(b => b.Theme)
                .FirstOrDefaultAsync(b =>
                    b.Slug == slug && b.IsActive);

            tenantContext.Blog = blog;
        }

        await _next(context);
    }
}
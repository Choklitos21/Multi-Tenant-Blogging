namespace MyTenants.Infrastructure.MultiTenancy;

public interface ITenantResolver
{
    string? ResolveTenantSlug(HttpContext context);
}
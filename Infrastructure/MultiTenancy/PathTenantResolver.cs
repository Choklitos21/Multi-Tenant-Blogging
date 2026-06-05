namespace MyTenants.Infrastructure.MultiTenancy;

public class PathTenantResolver : ITenantResolver
{
    // Resuelve slugs desde rutas como /blog/{slug}/...
    public string? ResolveTenantSlug(HttpContext context)
    {
        var segments = context.Request.Path.Value?
            .Split('/', StringSplitOptions.RemoveEmptyEntries);

        if (segments is null || segments.Length < 2)
            return null;

        // Esperamos: /blog/{slug}
        if (segments[0].Equals("blog", StringComparison.OrdinalIgnoreCase))
            return segments[1].ToLower();

        return null;
    }
}
namespace MyTenants.Infrastructure.MultiTenancy;

public class SubdomainTenantResolver : ITenantResolver
{
    private readonly string _baseDomain;

    public SubdomainTenantResolver(string baseDomain)
    {
        _baseDomain = baseDomain.ToLower();
    }

    // Resuelve slugs desde subdominios como juan.midominio.com
    public string? ResolveTenantSlug(HttpContext context)
    {
        var host = context.Request.Host.Host.ToLower();

        if (host == _baseDomain || host == $"www.{_baseDomain}")
            return null;

        if (host.EndsWith($".{_baseDomain}"))
        {
            var subdomain = host[..host.IndexOf($".{_baseDomain}")];
            return string.IsNullOrWhiteSpace(subdomain) ? null : subdomain;
        }

        return null;
    }
}
using MyTenants.Domain.Entities;

namespace MyTenants.Infrastructure.MultiTenancy;

public class TenantContext
{
    public Blog? Blog { get; set; }
    public bool HasTenant => Blog is not null;
}
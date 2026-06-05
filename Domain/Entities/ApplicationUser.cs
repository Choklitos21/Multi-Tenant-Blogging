using Microsoft.AspNetCore.Identity;

namespace MyTenants.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    // Un usuario puede tener múltiples blogs
    public ICollection<Blog> Blogs { get; set; } = new List<Blog>();
}
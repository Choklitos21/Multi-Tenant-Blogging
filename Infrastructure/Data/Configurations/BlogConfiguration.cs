using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyTenants.Domain.Entities;

namespace MyTenants.Infrastructure.Data.Configurations;

public class BlogConfiguration : IEntityTypeConfiguration<Blog>
{
    public void Configure(EntityTypeBuilder<Blog> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Slug)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(b => b.Slug)
            .IsUnique();

        builder.Property(b => b.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(b => b.Bio)
            .HasMaxLength(1000);

        builder.HasOne(b => b.Owner)
            .WithMany(u => u.Blogs)
            .HasForeignKey(b => b.OwnerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(b => b.Theme)
            .WithOne(t => t.Blog)
            .HasForeignKey<BlogTheme>(t => t.BlogId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
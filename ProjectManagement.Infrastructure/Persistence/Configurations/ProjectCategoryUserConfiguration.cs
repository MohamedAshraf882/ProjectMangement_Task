using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Infrastructure.Persistence.Configurations;

public class ProjectCategoryUserConfiguration : IEntityTypeConfiguration<ProjectCategoryUser>
{
    public void Configure(EntityTypeBuilder<ProjectCategoryUser> builder)
    {
        builder.ToTable("ProjectCategoryUsers");
        builder.HasKey(categoryUser => new { categoryUser.CategoryId, categoryUser.UserId });

        builder.Property(categoryUser => categoryUser.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        builder.HasOne(categoryUser => categoryUser.Category)
            .WithMany(category => category.Users)
            .HasForeignKey(categoryUser => categoryUser.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(categoryUser => categoryUser.User)
            .WithMany(user => user.CategoryUsers)
            .HasForeignKey(categoryUser => categoryUser.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

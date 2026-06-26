using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Domain.Constants;
using ProjectManagement.Domain.Entities;
using ProjectManagement.Domain.Interfaces;

namespace ProjectManagement.Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>(options), IUnitOfWork
{
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectTask> Tasks => Set<ProjectTask>();
    public DbSet<ProjectCategory> ProjectCategories => Set<ProjectCategory>();
    public DbSet<ProjectCategoryUser> ProjectCategoryUsers => Set<ProjectCategoryUser>();
    public DbSet<ProjectMember> ProjectMembers => Set<ProjectMember>();
    public DbSet<TaskAssignee> TaskAssignees => Set<TaskAssignee>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        var userRoleId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var adminRoleId = Guid.Parse("22222222-2222-2222-2222-222222222222");

        modelBuilder.Entity<IdentityRole<Guid>>().HasData(
            new IdentityRole<Guid>
            {
                Id = userRoleId,
                Name = ProjectManagement.Domain.Constants.UserRoles.User,
                NormalizedName = ProjectManagement.Domain.Constants.UserRoles.User.ToUpperInvariant(),
                ConcurrencyStamp = userRoleId.ToString()
            },
            new IdentityRole<Guid>
            {
                Id = adminRoleId,
                Name = ProjectManagement.Domain.Constants.UserRoles.Admin,
                NormalizedName = ProjectManagement.Domain.Constants.UserRoles.Admin.ToUpperInvariant(),
                ConcurrencyStamp = adminRoleId.ToString()
            });
    }
}

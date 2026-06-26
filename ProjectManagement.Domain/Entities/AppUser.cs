using Microsoft.AspNetCore.Identity;

namespace ProjectManagement.Domain.Entities;

public class AppUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Project> OwnedProjects { get; set; } = new List<Project>();
    public ICollection<ProjectMember> ProjectMemberships { get; set; } = new List<ProjectMember>();
    public ICollection<TaskAssignee> AssignedTasks { get; set; } = new List<TaskAssignee>();
    public ICollection<ProjectCategoryUser> CategoryUsers { get; set; } = new List<ProjectCategoryUser>();
}

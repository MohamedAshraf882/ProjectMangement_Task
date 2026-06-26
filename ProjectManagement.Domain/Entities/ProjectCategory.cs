namespace ProjectManagement.Domain.Entities;

public class ProjectCategory : IUserOwnedEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Guid UserId { get; set; }

    public AppUser? Owner { get; set; }
    public ICollection<Project> Projects { get; set; } = new List<Project>();
    public ICollection<ProjectCategoryUser> Users { get; set; } = new List<ProjectCategoryUser>();
}

namespace ProjectManagement.Domain.Entities;

public class ProjectCategoryUser
{
    public Guid CategoryId { get; set; }
    public Guid UserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ProjectCategory? Category { get; set; }
    public AppUser? User { get; set; }
}

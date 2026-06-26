namespace ProjectManagement.Domain.Entities;

public class TaskAssignee
{
    public Guid TaskId { get; set; }
    public Guid UserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ProjectTask? Task { get; set; }
    public AppUser? User { get; set; }
}

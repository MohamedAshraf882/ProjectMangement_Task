using ProjectManagement.Domain.Enums;

namespace ProjectManagement.Domain.Entities;

public class ProjectTask : IUserOwnedEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ProjectTaskStatus Status { get; set; } = ProjectTaskStatus.ToDo;
    public DateTime? DueDate { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public Guid ProjectId { get; set; }
    public Guid UserId { get; set; }

    public Project? Project { get; set; }
    public AppUser? CreatedBy { get; set; }
    public ICollection<TaskAssignee> Assignees { get; set; } = new List<TaskAssignee>();
}

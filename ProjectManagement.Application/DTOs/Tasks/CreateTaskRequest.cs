using ProjectManagement.Domain.Enums;

namespace ProjectManagement.Application.DTOs.Tasks;

public record CreateTaskRequest(
    string Title,
    string? Description,
    DateTime? DueDate,
    TaskPriority Priority,
    IReadOnlyList<Guid>? AssigneeUserIds);

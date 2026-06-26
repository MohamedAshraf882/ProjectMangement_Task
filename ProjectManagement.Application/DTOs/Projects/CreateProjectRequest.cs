namespace ProjectManagement.Application.DTOs.Projects;

public record CreateProjectRequest(
    string Name,
    string? Description,
    Guid? CategoryId,
    string? NewCategoryName,
    string? NewCategoryDescription,
    IReadOnlyList<Guid>? CategoryUserIds,
    IReadOnlyList<Guid>? ProjectMemberIds);

namespace ProjectManagement.Application.DTOs.Projects;

public record ProjectResponse(
    Guid Id,
    string Name,
    string? Description,
    DateTime CreatedAt,
    Guid CategoryId,
    string CategoryName,
    Guid OwnerUserId,
    IReadOnlyList<Guid> MemberIds);

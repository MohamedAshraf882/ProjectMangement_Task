namespace ProjectManagement.Application.DTOs.Categories;

public record CategoryResponse(
    Guid Id,
    string Name,
    string? Description,
    DateTime CreatedAt,
    Guid OwnerUserId,
    IReadOnlyList<Guid> UserIds);

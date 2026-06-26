namespace ProjectManagement.Application.DTOs.Categories;

public record CreateCategoryRequest(
    string Name,
    string? Description,
    IReadOnlyList<Guid>? UserIds);

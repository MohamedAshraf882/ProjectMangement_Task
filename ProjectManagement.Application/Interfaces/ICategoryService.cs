using ProjectManagement.Application.DTOs.Categories;

namespace ProjectManagement.Application.Interfaces;

public interface ICategoryService
{
    Task<CategoryResponse> CreateAsync(Guid userId, CreateCategoryRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CategoryResponse>> GetAllAsync(Guid userId, CancellationToken cancellationToken = default);
}

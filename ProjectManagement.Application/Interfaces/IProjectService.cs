using ProjectManagement.Application.DTOs.Projects;

namespace ProjectManagement.Application.Interfaces;

public interface IProjectService
{
    Task<ProjectResponse> CreateAsync(Guid userId, CreateProjectRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProjectResponse>> GetAllAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<ProjectResponse> GetByIdAsync(Guid userId, Guid id, CancellationToken cancellationToken = default);
    Task<ProjectResponse> UpdateAsync(Guid userId, Guid id, UpdateProjectRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid userId, Guid id, CancellationToken cancellationToken = default);
}

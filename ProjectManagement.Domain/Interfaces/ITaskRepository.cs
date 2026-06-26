using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Domain.Interfaces;

public interface ITaskRepository
{
    Task<IReadOnlyList<ProjectTask>> GetByProjectAsync(Guid projectId, Guid userId, CancellationToken cancellationToken = default);
    Task<ProjectTask?> GetByIdForUserAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);
    Task AddAsync(ProjectTask task, CancellationToken cancellationToken = default);
    void Delete(ProjectTask task);
}

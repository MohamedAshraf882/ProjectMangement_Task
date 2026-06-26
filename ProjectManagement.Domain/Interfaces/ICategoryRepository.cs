using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Domain.Interfaces;

public interface ICategoryRepository
{
    Task<IReadOnlyList<ProjectCategory>> GetAllForUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<ProjectCategory?> GetByIdForUserAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);
    Task<bool> ExistsForUserAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);
    Task AddAsync(ProjectCategory category, CancellationToken cancellationToken = default);
}

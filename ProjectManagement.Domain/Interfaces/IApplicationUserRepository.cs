namespace ProjectManagement.Domain.Interfaces;

public interface IApplicationUserRepository
{
    Task<IReadOnlyList<Guid>> GetExistingUserIdsAsync(IEnumerable<Guid> userIds, CancellationToken cancellationToken = default);
}

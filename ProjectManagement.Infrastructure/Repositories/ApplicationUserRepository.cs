using Microsoft.EntityFrameworkCore;
using ProjectManagement.Domain.Interfaces;
using ProjectManagement.Infrastructure.Persistence;

namespace ProjectManagement.Infrastructure.Repositories;

public class ApplicationUserRepository(ApplicationDbContext dbContext) : IApplicationUserRepository
{
    public async Task<IReadOnlyList<Guid>> GetExistingUserIdsAsync(IEnumerable<Guid> userIds, CancellationToken cancellationToken = default)
    {
        var distinctUserIds = userIds.Distinct().ToList();

        return await dbContext.Users
            .Where(user => distinctUserIds.Contains(user.Id))
            .Select(user => user.Id)
            .ToListAsync(cancellationToken);
    }
}

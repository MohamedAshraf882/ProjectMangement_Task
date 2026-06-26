using Microsoft.EntityFrameworkCore;
using ProjectManagement.Domain.Entities;
using ProjectManagement.Domain.Interfaces;
using ProjectManagement.Infrastructure.Persistence;

namespace ProjectManagement.Infrastructure.Repositories;

public class CategoryRepository(ApplicationDbContext dbContext) : ICategoryRepository
{
    public async Task<IReadOnlyList<ProjectCategory>> GetAllForUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await dbContext.ProjectCategories
            .AsNoTracking()
            .Include(category => category.Users)
            .Where(category => category.UserId == userId || category.Users.Any(user => user.UserId == userId))
            .OrderBy(category => category.Name)
            .ToListAsync(cancellationToken);
    }

    public Task<ProjectCategory?> GetByIdForUserAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        return dbContext.ProjectCategories
            .Include(category => category.Users)
            .FirstOrDefaultAsync(
                category => category.Id == id &&
                    (category.UserId == userId || category.Users.Any(user => user.UserId == userId)),
                cancellationToken);
    }

    public Task<bool> ExistsForUserAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        return dbContext.ProjectCategories.AnyAsync(
            category => category.Id == id &&
                (category.UserId == userId || category.Users.Any(user => user.UserId == userId)),
            cancellationToken);
    }

    public async Task AddAsync(ProjectCategory category, CancellationToken cancellationToken = default)
    {
        await dbContext.ProjectCategories.AddAsync(category, cancellationToken);
    }
}

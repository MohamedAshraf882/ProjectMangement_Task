using Microsoft.EntityFrameworkCore;
using ProjectManagement.Domain.Entities;
using ProjectManagement.Domain.Interfaces;
using ProjectManagement.Infrastructure.Persistence;

namespace ProjectManagement.Infrastructure.Repositories;

public class ProjectRepository(ApplicationDbContext dbContext) : IProjectRepository
{
    public async Task<IReadOnlyList<Project>> GetAllByUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await dbContext.Projects
            .AsNoTracking()
            .Include(project => project.Category)
            .Include(project => project.Members)
            .Where(project => project.UserId == userId || project.Members.Any(member => member.UserId == userId))
            .OrderByDescending(project => project.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public Task<Project?> GetByIdForUserAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        return dbContext.Projects
            .Include(project => project.Category)
            .Include(project => project.Members)
            .FirstOrDefaultAsync(
                project => project.Id == id &&
                    (project.UserId == userId || project.Members.Any(member => member.UserId == userId)),
                cancellationToken);
    }

    public Task<bool> ExistsForUserAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        return dbContext.Projects.AnyAsync(
            project => project.Id == id &&
                (project.UserId == userId || project.Members.Any(member => member.UserId == userId)),
            cancellationToken);
    }

    public async Task AddAsync(Project project, CancellationToken cancellationToken = default)
    {
        await dbContext.Projects.AddAsync(project, cancellationToken);
    }

    public void Delete(Project project)
    {
        dbContext.Projects.Remove(project);
    }
}

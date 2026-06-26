using Microsoft.EntityFrameworkCore;
using ProjectManagement.Domain.Entities;
using ProjectManagement.Domain.Interfaces;
using ProjectManagement.Infrastructure.Persistence;

namespace ProjectManagement.Infrastructure.Repositories;

public class TaskRepository(ApplicationDbContext dbContext) : ITaskRepository
{
    public async Task<IReadOnlyList<ProjectTask>> GetByProjectAsync(Guid projectId, Guid userId, CancellationToken cancellationToken = default)
    {
        return await dbContext.Tasks
            .AsNoTracking()
            .Where(task => task.ProjectId == projectId && task.UserId == userId)
            .OrderBy(task => task.DueDate)
            .ThenByDescending(task => task.Priority)
            .ToListAsync(cancellationToken);
    }

    public Task<ProjectTask?> GetByIdForUserAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        return dbContext.Tasks.FirstOrDefaultAsync(task => task.Id == id && task.UserId == userId, cancellationToken);
    }

    public async Task AddAsync(ProjectTask task, CancellationToken cancellationToken = default)
    {
        await dbContext.Tasks.AddAsync(task, cancellationToken);
    }

    public void Delete(ProjectTask task)
    {
        dbContext.Tasks.Remove(task);
    }
}

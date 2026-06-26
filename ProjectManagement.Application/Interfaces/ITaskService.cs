using ProjectManagement.Application.DTOs.Tasks;

namespace ProjectManagement.Application.Interfaces;

public interface ITaskService
{
    Task<TaskResponse> CreateAsync(Guid userId, Guid projectId, CreateTaskRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TaskResponse>> GetByProjectAsync(Guid userId, Guid projectId, CancellationToken cancellationToken = default);
    Task<TaskResponse> UpdateStatusAsync(Guid userId, Guid taskId, UpdateTaskStatusRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid userId, Guid taskId, CancellationToken cancellationToken = default);
}

using ProjectManagement.Application.DTOs.Tasks;
using ProjectManagement.Application.Exceptions;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Application.Validators;
using ProjectManagement.Domain.Entities;
using ProjectManagement.Domain.Interfaces;

namespace ProjectManagement.Application.Services;

public class TaskService(
    ITaskRepository taskRepository,
    IProjectRepository projectRepository,
    IApplicationUserRepository applicationUserRepository,
    IUnitOfWork unitOfWork,
    IRequestValidator<CreateTaskRequest> createValidator,
    IRequestValidator<UpdateTaskStatusRequest> statusValidator) : ITaskService
{
    public async Task<TaskResponse> CreateAsync(Guid userId, Guid projectId, CreateTaskRequest request, CancellationToken cancellationToken = default)
    {
        Validate(createValidator.Validate(request));

        if (!await projectRepository.ExistsForUserAsync(projectId, userId, cancellationToken))
        {
            throw new NotFoundException("Project was not found.");
        }

        var assigneeUserIds = await GetValidUserIdsOrThrowAsync(request.AssigneeUserIds, cancellationToken);

        var task = new ProjectTask
        {
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            DueDate = request.DueDate,
            Priority = request.Priority,
            ProjectId = projectId,
            UserId = userId
        };

        foreach (var assigneeUserId in assigneeUserIds)
        {
            task.Assignees.Add(new TaskAssignee
            {
                TaskId = task.Id,
                UserId = assigneeUserId
            });
        }

        await taskRepository.AddAsync(task, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Map(task);
    }

    public async Task<IReadOnlyList<TaskResponse>> GetByProjectAsync(Guid userId, Guid projectId, CancellationToken cancellationToken = default)
    {
        if (!await projectRepository.ExistsForUserAsync(projectId, userId, cancellationToken))
        {
            throw new NotFoundException("Project was not found.");
        }

        var tasks = await taskRepository.GetByProjectAsync(projectId, userId, cancellationToken);
        return tasks.Select(Map).ToList();
    }

    public async Task<TaskResponse> UpdateStatusAsync(Guid userId, Guid taskId, UpdateTaskStatusRequest request, CancellationToken cancellationToken = default)
    {
        Validate(statusValidator.Validate(request));

        var task = await GetTaskOrThrowAsync(userId, taskId, cancellationToken);
        task.Status = request.Status;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Map(task);
    }

    public async Task DeleteAsync(Guid userId, Guid taskId, CancellationToken cancellationToken = default)
    {
        var task = await GetTaskOrThrowAsync(userId, taskId, cancellationToken);
        taskRepository.Delete(task);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<ProjectTask> GetTaskOrThrowAsync(Guid userId, Guid taskId, CancellationToken cancellationToken)
    {
        return await taskRepository.GetByIdForUserAsync(taskId, userId, cancellationToken)
            ?? throw new NotFoundException("Task was not found.");
    }

    private static TaskResponse Map(ProjectTask task)
    {
        return new TaskResponse(
            task.Id,
            task.Title,
            task.Description,
            task.Status,
            task.DueDate,
            task.Priority,
            task.ProjectId,
            task.UserId,
            task.Assignees.Select(assignee => assignee.UserId).ToList());
    }

    private async Task<HashSet<Guid>> GetValidUserIdsOrThrowAsync(IReadOnlyList<Guid>? userIds, CancellationToken cancellationToken)
    {
        var distinctUserIds = userIds?.Where(id => id != Guid.Empty).Distinct().ToList() ?? [];
        if (distinctUserIds.Count == 0)
        {
            return [];
        }

        var existingUserIds = await applicationUserRepository.GetExistingUserIdsAsync(distinctUserIds, cancellationToken);
        if (existingUserIds.Count != distinctUserIds.Count)
        {
            throw new ValidationException(["One or more selected assignees do not exist."]);
        }

        return existingUserIds.ToHashSet();
    }

    private static void Validate(IReadOnlyList<string> errors)
    {
        if (errors.Count > 0)
        {
            throw new ValidationException(errors);
        }
    }
}

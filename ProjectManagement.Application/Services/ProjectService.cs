using ProjectManagement.Application.DTOs.Projects;
using ProjectManagement.Application.Exceptions;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Application.Validators;
using ProjectManagement.Domain.Entities;
using ProjectManagement.Domain.Interfaces;

namespace ProjectManagement.Application.Services;

public class ProjectService(
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork,
    IRequestValidator<CreateProjectRequest> createValidator,
    IRequestValidator<UpdateProjectRequest> updateValidator) : IProjectService
{
    public async Task<ProjectResponse> CreateAsync(Guid userId, CreateProjectRequest request, CancellationToken cancellationToken = default)
    {
        Validate(createValidator.Validate(request));

        var project = new Project
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            UserId = userId
        };

        await projectRepository.AddAsync(project, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Map(project);
    }

    public async Task<IReadOnlyList<ProjectResponse>> GetAllAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var projects = await projectRepository.GetAllByUserAsync(userId, cancellationToken);
        return projects.Select(Map).ToList();
    }

    public async Task<ProjectResponse> GetByIdAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
    {
        var project = await GetProjectOrThrowAsync(userId, id, cancellationToken);
        return Map(project);
    }

    public async Task<ProjectResponse> UpdateAsync(Guid userId, Guid id, UpdateProjectRequest request, CancellationToken cancellationToken = default)
    {
        Validate(updateValidator.Validate(request));

        var project = await GetProjectOrThrowAsync(userId, id, cancellationToken);
        project.Name = request.Name.Trim();
        project.Description = request.Description?.Trim();

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Map(project);
    }

    public async Task DeleteAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
    {
        var project = await GetProjectOrThrowAsync(userId, id, cancellationToken);
        projectRepository.Delete(project);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<Project> GetProjectOrThrowAsync(Guid userId, Guid id, CancellationToken cancellationToken)
    {
        return await projectRepository.GetByIdForUserAsync(id, userId, cancellationToken)
            ?? throw new NotFoundException("Project was not found.");
    }

    private static ProjectResponse Map(Project project)
    {
        return new ProjectResponse(project.Id, project.Name, project.Description, project.CreatedAt);
    }

    private static void Validate(IReadOnlyList<string> errors)
    {
        if (errors.Count > 0)
        {
            throw new ValidationException(errors);
        }
    }
}

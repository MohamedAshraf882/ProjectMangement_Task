using ProjectManagement.Application.DTOs.Projects;
using ProjectManagement.Application.Exceptions;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Application.Validators;
using ProjectManagement.Domain.Entities;
using ProjectManagement.Domain.Interfaces;

namespace ProjectManagement.Application.Services;

public class ProjectService(
    IProjectRepository projectRepository,
    ICategoryRepository categoryRepository,
    IApplicationUserRepository applicationUserRepository,
    IUnitOfWork unitOfWork,
    IRequestValidator<CreateProjectRequest> createValidator,
    IRequestValidator<UpdateProjectRequest> updateValidator) : IProjectService
{
    public async Task<ProjectResponse> CreateAsync(Guid userId, CreateProjectRequest request, CancellationToken cancellationToken = default)
    {
        Validate(createValidator.Validate(request));

        var category = await ResolveCategoryAsync(userId, request, cancellationToken);
        var projectMemberIds = await GetValidUserIdsOrThrowAsync(request.ProjectMemberIds, cancellationToken);
        var categoryUserIds = await GetValidUserIdsOrThrowAsync(request.CategoryUserIds, cancellationToken);

        categoryUserIds.Add(userId);
        foreach (var memberId in projectMemberIds)
        {
            categoryUserIds.Add(memberId);
        }

        foreach (var categoryUserId in categoryUserIds)
        {
            if (category.Users.All(user => user.UserId != categoryUserId))
            {
                category.Users.Add(new ProjectCategoryUser
                {
                    CategoryId = category.Id,
                    UserId = categoryUserId
                });
            }
        }

        var project = new Project
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            UserId = userId,
            Category = category
        };

        foreach (var memberId in projectMemberIds.Where(id => id != userId))
        {
            project.Members.Add(new ProjectMember
            {
                ProjectId = project.Id,
                UserId = memberId
            });
        }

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
        return new ProjectResponse(
            project.Id,
            project.Name,
            project.Description,
            project.CreatedAt,
            project.CategoryId,
            project.Category?.Name ?? string.Empty,
            project.UserId,
            project.Members.Select(member => member.UserId).ToList());
    }

    private async Task<ProjectCategory> ResolveCategoryAsync(Guid userId, CreateProjectRequest request, CancellationToken cancellationToken)
    {
        if (request.CategoryId is not null)
        {
            return await categoryRepository.GetByIdForUserAsync(request.CategoryId.Value, userId, cancellationToken)
                ?? throw new NotFoundException("Category was not found or is not assigned to this user.");
        }

        var category = new ProjectCategory
        {
            Name = request.NewCategoryName!.Trim(),
            Description = request.NewCategoryDescription?.Trim(),
            UserId = userId
        };

        category.Users.Add(new ProjectCategoryUser
        {
            CategoryId = category.Id,
            UserId = userId
        });

        await categoryRepository.AddAsync(category, cancellationToken);
        return category;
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
            throw new ValidationException(["One or more selected users do not exist."]);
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

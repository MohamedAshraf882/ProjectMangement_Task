using ProjectManagement.Application.DTOs.Categories;
using ProjectManagement.Application.Exceptions;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Application.Validators;
using ProjectManagement.Domain.Entities;
using ProjectManagement.Domain.Interfaces;

namespace ProjectManagement.Application.Services;

public class CategoryService(
    ICategoryRepository categoryRepository,
    IApplicationUserRepository applicationUserRepository,
    IUnitOfWork unitOfWork,
    IRequestValidator<CreateCategoryRequest> createValidator) : ICategoryService
{
    public async Task<CategoryResponse> CreateAsync(Guid userId, CreateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        Validate(createValidator.Validate(request));

        var categoryUserIds = await GetValidUserIdsOrThrowAsync(request.UserIds, cancellationToken);
        categoryUserIds.Add(userId);

        var category = new ProjectCategory
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            UserId = userId
        };

        foreach (var categoryUserId in categoryUserIds)
        {
            category.Users.Add(new ProjectCategoryUser
            {
                CategoryId = category.Id,
                UserId = categoryUserId
            });
        }

        await categoryRepository.AddAsync(category, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Map(category);
    }

    public async Task<IReadOnlyList<CategoryResponse>> GetAllAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var categories = await categoryRepository.GetAllForUserAsync(userId, cancellationToken);
        return categories.Select(Map).ToList();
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
            throw new ValidationException(["One or more selected category users do not exist."]);
        }

        return existingUserIds.ToHashSet();
    }

    private static CategoryResponse Map(ProjectCategory category)
    {
        return new CategoryResponse(
            category.Id,
            category.Name,
            category.Description,
            category.CreatedAt,
            category.UserId,
            category.Users.Select(user => user.UserId).ToList());
    }

    private static void Validate(IReadOnlyList<string> errors)
    {
        if (errors.Count > 0)
        {
            throw new ValidationException(errors);
        }
    }
}

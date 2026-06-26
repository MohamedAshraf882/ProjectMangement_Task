using ProjectManagement.Application.DTOs.Projects;

namespace ProjectManagement.Application.Validators;

public class CreateProjectRequestValidator : IRequestValidator<CreateProjectRequest>
{
    public IReadOnlyList<string> Validate(CreateProjectRequest request)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            errors.Add("Project name is required.");
        }
        else if (request.Name.Length > 150)
        {
            errors.Add("Project name must not exceed 150 characters.");
        }

        if (request.Description?.Length > 1000)
        {
            errors.Add("Project description must not exceed 1000 characters.");
        }

        if (request.CategoryId is null && string.IsNullOrWhiteSpace(request.NewCategoryName))
        {
            errors.Add("Select an existing category or provide a new category name.");
        }

        if (request.CategoryId is not null && !string.IsNullOrWhiteSpace(request.NewCategoryName))
        {
            errors.Add("Use either an existing category or a new category, not both.");
        }

        if (request.NewCategoryName?.Length > 150)
        {
            errors.Add("Category name must not exceed 150 characters.");
        }

        if (request.NewCategoryDescription?.Length > 1000)
        {
            errors.Add("Category description must not exceed 1000 characters.");
        }

        return errors;
    }
}

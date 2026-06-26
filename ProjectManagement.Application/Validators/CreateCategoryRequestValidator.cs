using ProjectManagement.Application.DTOs.Categories;

namespace ProjectManagement.Application.Validators;

public class CreateCategoryRequestValidator : IRequestValidator<CreateCategoryRequest>
{
    public IReadOnlyList<string> Validate(CreateCategoryRequest request)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            errors.Add("Category name is required.");
        }
        else if (request.Name.Length > 150)
        {
            errors.Add("Category name must not exceed 150 characters.");
        }

        if (request.Description?.Length > 1000)
        {
            errors.Add("Category description must not exceed 1000 characters.");
        }

        return errors;
    }
}

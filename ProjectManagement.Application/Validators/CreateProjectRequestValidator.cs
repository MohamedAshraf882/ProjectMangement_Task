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

        return errors;
    }
}

using ProjectManagement.Application.DTOs.Tasks;
using ProjectManagement.Domain.Enums;

namespace ProjectManagement.Application.Validators;

public class CreateTaskRequestValidator : IRequestValidator<CreateTaskRequest>
{
    public IReadOnlyList<string> Validate(CreateTaskRequest request)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            errors.Add("Task title is required.");
        }
        else if (request.Title.Length > 150)
        {
            errors.Add("Task title must not exceed 150 characters.");
        }

        if (request.Description?.Length > 1000)
        {
            errors.Add("Task description must not exceed 1000 characters.");
        }

        if (!Enum.IsDefined(typeof(TaskPriority), request.Priority))
        {
            errors.Add("Task priority is invalid.");
        }

        return errors;
    }
}

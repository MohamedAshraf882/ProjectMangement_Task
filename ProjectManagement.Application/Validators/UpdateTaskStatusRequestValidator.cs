using ProjectManagement.Application.DTOs.Tasks;
using ProjectManagement.Domain.Enums;

namespace ProjectManagement.Application.Validators;

public class UpdateTaskStatusRequestValidator : IRequestValidator<UpdateTaskStatusRequest>
{
    public IReadOnlyList<string> Validate(UpdateTaskStatusRequest request)
    {
        return Enum.IsDefined(typeof(ProjectTaskStatus), request.Status)
            ? Array.Empty<string>()
            : ["Task status is invalid."];
    }
}

using ProjectManagement.Application.DTOs.Auth;

namespace ProjectManagement.Application.Validators;

public class LoginRequestValidator : IRequestValidator<LoginRequest>
{
    public IReadOnlyList<string> Validate(LoginRequest request)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            errors.Add("Email is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Password))
        {
            errors.Add("Password is required.");
        }

        return errors;
    }
}

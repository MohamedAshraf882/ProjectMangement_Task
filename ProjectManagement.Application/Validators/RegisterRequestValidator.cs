using System.Text.RegularExpressions;
using ProjectManagement.Application.DTOs.Auth;

namespace ProjectManagement.Application.Validators;

public class RegisterRequestValidator : IRequestValidator<RegisterRequest>
{
    private static readonly Regex EmailRegex = new("^[^@\\s]+@[^@\\s]+\\.[^@\\s]+$", RegexOptions.Compiled);

    public IReadOnlyList<string> Validate(RegisterRequest request)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.FullName))
        {
            errors.Add("Full name is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Email) || !EmailRegex.IsMatch(request.Email))
        {
            errors.Add("A valid email is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 6)
        {
            errors.Add("Password must be at least 6 characters.");
        }

        return errors;
    }
}

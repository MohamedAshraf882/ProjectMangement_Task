namespace ProjectManagement.Application.Exceptions;

public class ValidationException(IReadOnlyList<string> errors) : Exception("Validation failed")
{
    public IReadOnlyList<string> Errors { get; } = errors;
}

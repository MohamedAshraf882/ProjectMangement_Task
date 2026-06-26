namespace ProjectManagement.Application.Validators;

public interface IRequestValidator<in TRequest>
{
    IReadOnlyList<string> Validate(TRequest request);
}

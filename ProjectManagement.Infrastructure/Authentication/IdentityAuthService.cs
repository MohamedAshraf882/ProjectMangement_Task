using Microsoft.AspNetCore.Identity;
using ProjectManagement.Application.DTOs.Auth;
using ProjectManagement.Application.Exceptions;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Application.Validators;
using ProjectManagement.Domain.Constants;
using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Infrastructure.Authentication;

public class IdentityAuthService(
    UserManager<AppUser> userManager,
    RoleManager<IdentityRole<Guid>> roleManager,
    IJwtService jwtService,
    IRequestValidator<RegisterRequest> registerValidator,
    IRequestValidator<LoginRequest> loginValidator) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        Validate(registerValidator.Validate(request));

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var existingUser = await userManager.FindByEmailAsync(normalizedEmail);
        if (existingUser is not null)
        {
            throw new ConflictException("Email is already registered.");
        }

        await EnsureUserRoleExistsAsync();

        var user = new AppUser
        {
            FullName = request.FullName.Trim(),
            UserName = normalizedEmail,
            Email = normalizedEmail,
            EmailConfirmed = true
        };

        var createResult = await userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            throw new ValidationException(createResult.Errors.Select(error => error.Description).ToList());
        }

        var roleResult = await userManager.AddToRoleAsync(user, UserRoles.User);
        if (!roleResult.Succeeded)
        {
            throw new ValidationException(roleResult.Errors.Select(error => error.Description).ToList());
        }

        return await CreateAuthResponseAsync(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        Validate(loginValidator.Validate(request));

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await userManager.FindByEmailAsync(normalizedEmail);

        if (user is null || !await userManager.CheckPasswordAsync(user, request.Password))
        {
            throw new UnauthorizedAccessAppException("Invalid email or password.");
        }

        return await CreateAuthResponseAsync(user);
    }

    private async Task<AuthResponse> CreateAuthResponseAsync(AppUser user)
    {
        var roles = await userManager.GetRolesAsync(user);
        var tokenResult = jwtService.GenerateToken(user, roles);
        var primaryRole = roles.FirstOrDefault() ?? UserRoles.User;

        return new AuthResponse(user.Id, user.FullName, user.Email ?? string.Empty, primaryRole, tokenResult.Token, tokenResult.ExpiresAt);
    }

    private async Task EnsureUserRoleExistsAsync()
    {
        if (!await roleManager.RoleExistsAsync(UserRoles.User))
        {
            await roleManager.CreateAsync(new IdentityRole<Guid>(UserRoles.User));
        }
    }

    private static void Validate(IReadOnlyList<string> errors)
    {
        if (errors.Count > 0)
        {
            throw new ValidationException(errors);
        }
    }
}

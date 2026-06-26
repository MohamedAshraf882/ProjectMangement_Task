using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface IJwtService
{
    (string Token, DateTime ExpiresAt) GenerateToken(AppUser user, IEnumerable<string> roles);
}

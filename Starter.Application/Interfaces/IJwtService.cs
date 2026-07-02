using Starter.Domain.Enums;

namespace Starter.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(Guid userId, string username, UserRole role);
}

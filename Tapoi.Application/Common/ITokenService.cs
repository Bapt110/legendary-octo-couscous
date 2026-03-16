using Tapoi.Domain.Entities;

namespace Tapoi.Application.Common;

public interface ITokenService
{
    string GenerateToken(User user);
}


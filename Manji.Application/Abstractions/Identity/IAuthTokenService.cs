using Manji.Domain.Entities.Identity;

namespace Manji.Application.Abstractions.Identity
{
    public interface IAuthTokenService
    {
        AuthToken GenerateToken(User user);
    }
}

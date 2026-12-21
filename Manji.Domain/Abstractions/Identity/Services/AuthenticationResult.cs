using Manji.Domain.Entities.Identity;

namespace Manji.Domain.Abstractions.Identity.Services
{
    public sealed record AuthenticationResult(AuthenticationStatus Status, User? User = null);
}

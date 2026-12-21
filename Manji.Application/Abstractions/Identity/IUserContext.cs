using Manji.Domain.Entities.Identity;

namespace Manji.Application.Abstractions.Identity
{
    public interface IUserContext
    {
        bool IsAuthenticated { get; }
        Guid Id { get; }
        string Email { get; }
        string Name { get; }
        UserRole Role { get; }
    }
}

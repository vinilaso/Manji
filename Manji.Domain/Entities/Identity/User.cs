using Manji.Domain.Errors.Identity;
using Manji.Domain.Patterns.Results;
using Microsoft.AspNetCore.Identity;

namespace Manji.Domain.Entities.Identity
{
    public sealed class User : IdentityUser<Guid>, IDomainEntity
    {
        public string FullName { get; private set; } = string.Empty;
        public UserRole Role { get; private set; } = UserRole.Member;
        public AccessStatus AccessStatus { get; private set; } = AccessStatus.Pending;
        public DateTimeOffset CreatedAt { get; private set; }

        private User(string fullName, string email, DateTimeOffset now)
        {
            Id = Guid.NewGuid();
            FullName = fullName;
            Email = email;
            UserName = email;
            AccessStatus = AccessStatus.Approved;
            CreatedAt = now;
        }

        public static Result<User> CreateFrom(AccessRequest request, DateTimeOffset now)
        {
            ArgumentNullException.ThrowIfNull(request);

            if (request.Status is not AccessRequestStatus.Approved)
                return AccessRequestErrors.NotApproved;

            return new User(request.Name, request.Email, now);
        }

        private User()
        {
        }
    }
}

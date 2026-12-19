using Microsoft.AspNetCore.Identity;

namespace Manji.Domain.Entities.Identity
{
    public sealed class User : IdentityUser<Guid>, IDomainEntity
    {
        public string FullName { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.Member;
        public AccessStatus AccessStatus { get; set; } = AccessStatus.Pending;
        public DateTimeOffset CreatedAt { get; set; }

        public User(string fullName, string email)
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTimeOffset.UtcNow;
            Email = email;
            FullName = fullName;
            UserName = email;
        }

        private User()
        {
        }
    }
}

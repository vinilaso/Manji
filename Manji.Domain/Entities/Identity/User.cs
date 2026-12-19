using Microsoft.AspNetCore.Identity;

namespace Manji.Domain.Entities.Identity
{
    public sealed class User : IdentityUser<Guid>, IDomainEntity
    {
        public string FullName { get; private set; } = string.Empty;
        public UserRole Role { get; private set; } = UserRole.Member;
        public DateTimeOffset CreatedAt { get; private set; }

        private User()
        {
        }

        public static User Create(string name, string email, DateTimeOffset now)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentException.ThrowIfNullOrWhiteSpace(email);

            return new User
            {
                Id = Guid.NewGuid(),
                FullName = name.Trim(),
                Email = EmailAddress.Normalize(email),
                UserName = email,
                CreatedAt = now
            };
        }
    }
}

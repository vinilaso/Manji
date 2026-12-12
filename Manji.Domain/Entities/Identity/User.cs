using Microsoft.AspNetCore.Identity;

namespace Manji.Domain.Entities.Identity
{
    public sealed class User : IdentityUser<Guid>
    {
        public string FullName { get; set; } = string.Empty;
    }
}

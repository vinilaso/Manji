using Manji.Domain.Abstractions.Identity.Repositories;
using Manji.Domain.Entities.Identity;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Manji.Infrastructure.Repositories.Identity
{
    internal sealed class UserRepository(ManjiContext context) : AbstractRepository<User>(context), IUserRepository
    {
        public Task<UserRole?> FindUserRoleAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return Set
                .Where(user => user.Id == id)
                .Select(user => (UserRole?)user.Role)
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}

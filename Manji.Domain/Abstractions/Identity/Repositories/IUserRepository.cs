using Manji.Domain.Abstractions.Database;
using Manji.Domain.Entities.Identity;

namespace Manji.Domain.Abstractions.Identity.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
        Task<UserRole?> FindUserRoleAsync(Guid id, CancellationToken cancellationToken = default);
        Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken = default);
    }
}

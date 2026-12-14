using Manji.Domain.Abstractions.Database;
using Manji.Domain.Entities.Identity;

namespace Manji.Domain.Abstractions.Identity.Repositories
{
    public interface IAccessRequestRepository : IRepository<AccessRequest>
    {
        Task<AccessRequest?> FindByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task<bool> ExistsPendingByEmailAsync(string email, CancellationToken cancellationToken = default);
    }
}

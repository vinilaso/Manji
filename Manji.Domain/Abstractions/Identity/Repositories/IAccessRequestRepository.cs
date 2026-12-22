using Manji.Domain.Abstractions.Database;
using Manji.Domain.Entities.Identity;

namespace Manji.Domain.Abstractions.Identity.Repositories
{
    public interface IAccessRequestRepository : IRepository<AccessRequest>
    {
        Task<AccessRequest?> FindByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task<AccessRequest?> FindPendingByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task<AccessRequest?> FindByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<AccessRequest>> FindAllByStatusAsync(AccessRequestStatus status, CancellationToken cancellationToken = default);
    }
}

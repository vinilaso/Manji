using Manji.Domain.Entities.Identity;

namespace Manji.Domain.Abstractions.Identity.Repositories
{
    public interface IAccessRequestRepository
    {
        Task<AccessRequest?> FindByEmailAsync(string email, CancellationToken cancellationToken = default);
    }
}

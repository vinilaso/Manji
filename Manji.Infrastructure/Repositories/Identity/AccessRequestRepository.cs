using Manji.Domain.Abstractions.Identity.Repositories;
using Manji.Domain.Entities.Identity;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Manji.Infrastructure.Repositories.Identity
{
    internal sealed class AccessRequestRepository(ManjiContext context) : AbstractRepository<AccessRequest>(context), IAccessRequestRepository
    {
        public Task<AccessRequest?> FindPendingByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            string normalizedEmail = EmailAddress.Normalize(email);
            return Set.FirstOrDefaultAsync(entity => entity.Email == normalizedEmail && entity.Status == AccessRequestStatus.Pending, cancellationToken);
        }

        public Task<AccessRequest?> FindByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            string normalizedEmail = EmailAddress.Normalize(email);
            return Set.FirstOrDefaultAsync(entity => entity.Email == normalizedEmail, cancellationToken);
        }

        public Task<AccessRequest?> FindByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default)
        {
            return Set.FirstOrDefaultAsync(entity => entity.TokenHash == tokenHash, cancellationToken);
        }

        public async Task<IReadOnlyList<AccessRequest>> FindAllByStatusAsync(AccessRequestStatus status, CancellationToken cancellationToken = default)
        {
            return await Set
                .Where(entity => entity.Status == status)
                .ToListAsync(cancellationToken);
        }
    }
}

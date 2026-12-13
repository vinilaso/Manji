using Manji.Domain.Abstractions.Identity.Repositories;
using Manji.Domain.Entities.Identity;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Manji.Infrastructure.Repositories.Identity
{
    internal sealed class AccessRequestRepository(ManjiContext context) : AbstractRepository<AccessRequest>(context), IAccessRequestRepository
    {
        public Task<AccessRequest?> FindByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            return Set.FirstOrDefaultAsync(entity => entity.Email == email, cancellationToken);
        }
    }
}

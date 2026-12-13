using Manji.Domain.Abstractions.Database;

namespace Manji.Infrastructure.Database
{
    internal sealed class UnitOfWork(ManjiContext context) : IUnitOfWork
    {
        public async Task<bool> CommitChangesAsync(CancellationToken cancellationToken = default)
        {
            int rowsAffected = await context.SaveChangesAsync(cancellationToken);
            return rowsAffected > 0;
        }
    }
}

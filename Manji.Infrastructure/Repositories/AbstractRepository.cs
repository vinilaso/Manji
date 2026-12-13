using Manji.Domain.Abstractions.Database;
using Manji.Domain.Entities;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Manji.Infrastructure.Repositories
{
    internal abstract class AbstractRepository<T>(ManjiContext context) : IRepository<T> where T : class, IDomainEntity
    {
        protected ManjiContext Context => context;
        protected DbSet<T> Set => context.Set<T>();

        public virtual async Task AddAsync(T entity, CancellationToken cancellationToken = default)
        {
            await Set.AddAsync(entity, cancellationToken);
        }

        public virtual Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return Set.AnyAsync(entity => entity.Id == id, cancellationToken);
        }

        public virtual Task<T?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return Set.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);
        }

        public void Remove(T entity)
        {
            Set.Remove(entity);
        }
    }
}

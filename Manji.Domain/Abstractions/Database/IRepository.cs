using Manji.Domain.Entities;

namespace Manji.Domain.Abstractions.Database
{
    public interface IRepository<T> where T : IDomainEntity
    {
        Task AddAsync(T entity, CancellationToken cancellationToken = default);
        Task<T?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
        void Remove(T entity);
    }
}

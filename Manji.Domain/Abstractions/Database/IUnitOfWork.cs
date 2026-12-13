namespace Manji.Domain.Abstractions.Database
{
    public interface IUnitOfWork
    {
        Task<bool> CommitChangesAsync(CancellationToken cancellationToken = default);
    }
}

using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Abstractions.Identity.Services
{
    public interface IIdentityService
    {
        Task<Result<Guid>> RegisterUserAsync(string email, string name, string password, CancellationToken cancellationToken = default);
    }
}

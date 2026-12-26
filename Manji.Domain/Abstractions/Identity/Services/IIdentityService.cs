using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Abstractions.Identity.Services
{
    public interface IIdentityService
    {
        Task<Result<Guid>> RegisterUserAsync(string email, string name, string password, CancellationToken cancellationToken = default);
        Task<AuthenticationResult> AuthenticateAsync(string email, string password, CancellationToken cancellationToken = default);
        Task<Result<string>> GeneratePasswordResetTokenAsync(string email);
        Task<Result> ResetPasswordAsync(string email, string token, string newPassword, CancellationToken cancellationToken = default);
    }
}

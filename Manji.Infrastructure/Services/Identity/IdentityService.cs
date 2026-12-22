using Manji.Domain.Abstractions.Identity.Services;
using Manji.Domain.Entities.Identity;
using Manji.Domain.Errors.Identity;
using Manji.Domain.Patterns.Results;
using Microsoft.AspNetCore.Identity;

namespace Manji.Infrastructure.Services.Identity
{
    internal sealed class IdentityService(UserManager<User> userManager, SignInManager<User> signInManager) : IIdentityService
    {
        public async Task<AuthenticationResult> AuthenticateAsync(string email, string password, CancellationToken cancellationToken = default)
        {
            User? user = await userManager.FindByEmailAsync(email);

            if (user is null)
                return new AuthenticationResult(AuthenticationStatus.InvalidCredentials);

            SignInResult signIn = await signInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true);

            if (signIn.Succeeded)
                return new AuthenticationResult(AuthenticationStatus.Success, user);

            if (signIn.IsLockedOut)
                return new AuthenticationResult(AuthenticationStatus.LockedOut, user);

            return new AuthenticationResult(AuthenticationStatus.InvalidCredentials);
        }

        public async Task<Result<string>> GeneratePasswordResetTokenAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return UserErrors.NotFoundByEmail;

            if (await userManager.FindByEmailAsync(email.Trim()) is not User user)
                return UserErrors.NotFoundByEmail;

            string token = await userManager.GeneratePasswordResetTokenAsync(user);

            if (string.IsNullOrWhiteSpace(token))
                return UserErrors.PasswordResetFailure;

            return token;
        }

        public async Task<Result<Guid>> RegisterUserAsync(string email, string name, string password, CancellationToken cancellationToken = default)
        {
            User user = User.Create(name, email, DateTime.UtcNow);
            IdentityResult? result = await userManager.CreateAsync(user, password);

            if (result.Succeeded)
                return user.Id;

            IdentityError? blockingError = result.Errors.First();


            return blockingError.Code switch
            {
                nameof(IdentityErrorDescriber.DuplicateUserName) or
                nameof(IdentityErrorDescriber.DuplicateEmail) or
                nameof(IdentityErrorDescriber.ConcurrencyFailure) => Error.Conflict(blockingError.Code, blockingError.Description),

                _ => Error.Validation(blockingError.Code, blockingError.Description)
            };
        }
    }
}

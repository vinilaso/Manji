using Manji.Domain.Abstractions.Identity.Services;
using Manji.Domain.Entities.Identity;
using Manji.Domain.Patterns.Results;
using Microsoft.AspNetCore.Identity;

namespace Manji.Infrastructure.Services.Identity
{
    internal sealed class IdentityService(UserManager<User> userManager) : IIdentityService
    {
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

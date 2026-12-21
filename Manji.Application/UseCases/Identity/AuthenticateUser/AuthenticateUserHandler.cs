using Manji.Application.Abstractions.Identity;
using Manji.Domain.Abstractions.Identity.Services;
using Manji.Domain.Entities.Identity;
using Manji.Domain.Errors.Identity;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Identity.AuthenticateUser
{
    internal sealed class AuthenticateUserHandler(IIdentityService identityService, IAuthTokenService tokenService) : IRequestHandler<AuthenticateUserCommand, Result<AuthToken>>
    {
        public async Task<Result<AuthToken>> Handle(AuthenticateUserCommand request, CancellationToken cancellationToken)
        {
            AuthenticationResult authentication = await identityService.AuthenticateAsync(request.Email, request.Password, cancellationToken);

            if (authentication.User is not User user)
                return UserErrors.InvalidCredentials;

            return authentication.Status switch
            {
                AuthenticationStatus.Success => tokenService.GenerateToken(user),
                _ => UserErrors.InvalidCredentials
            };
        }
    }
}

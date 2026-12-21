using Manji.Application.Abstractions.Identity;
using Manji.Domain.Abstractions.Identity.Repositories;
using Manji.Domain.Entities.Identity;
using Manji.Domain.Errors.Identity;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Identity.GetAuthenticatedUser
{
    internal sealed class GetAuthenticatedUserHandler(IUserRepository userRepository, IUserContext userContext) : IRequestHandler<GetAuthenticatedUserCommand, Result<UserResponse>>
    {
        public async Task<Result<UserResponse>> Handle(GetAuthenticatedUserCommand request, CancellationToken cancellationToken)
        {
            if (!userContext.IsAuthenticated)
                return UserErrors.AuthenticationRequired;

            if (await userRepository.FindByIdAsync(userContext.Id, cancellationToken) is not User user)
                return UserErrors.NotFound;

            return UserResponse.From(user);
        }
    }
}

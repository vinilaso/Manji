using Manji.Application.Abstractions.Identity;
using Manji.Application.Messaging;
using Manji.Domain.Abstractions.Identity.Repositories;
using Manji.Domain.Entities.Identity;
using Manji.Domain.Errors.Identity;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.Behaviors
{
    internal sealed class UserAuthorizationBehavior<TRequest, TResponse>(
        IUserContext userContext,
        IUserRepository userRepository) : 
        IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            if (request is not ILoggedUserScopedRequest)
                return await next(cancellationToken);

            if (!userContext.IsAuthenticated)
                return CreateError(UserErrors.AuthenticationRequired);

            if (request is not IAdminScopedRequest)
                return await next(cancellationToken);

            UserRole? role = await userRepository.FindUserRoleAsync(userContext.Id, cancellationToken);

            if (role is null)
                return CreateError(UserErrors.NotFound);

            if (!role.Value.IsAdmin)
                return CreateError(UserErrors.AdminRequired);

            return await next(cancellationToken);
        }

        private static TResponse CreateError(Error error)
        {
            return ResultFailureFactory<TResponse>.Create(error);
        }
    }
}

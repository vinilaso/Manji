using Manji.Application.Messaging;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Identity.GetAuthenticatedUser
{
    public sealed record GetAuthenticatedUserCommand : ICommand<Result<UserResponse>>, ILoggedUserScopedRequest;
}

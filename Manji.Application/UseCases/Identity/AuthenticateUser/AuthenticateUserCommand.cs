using Manji.Application.Abstractions.Identity;
using Manji.Application.Messaging;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Identity.AuthenticateUser
{
    public sealed record AuthenticateUserCommand(string Email, string Password) : ICommand<Result<AuthToken>>;
}

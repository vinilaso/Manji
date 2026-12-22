using Manji.Application.Messaging;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Identity.RequestPasswordReset
{
    public sealed record RequestPasswordResetCommand(string Email) : ICommand<Result>;
}

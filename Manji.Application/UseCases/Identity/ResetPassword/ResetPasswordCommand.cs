using Manji.Application.Messaging;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Identity.ResetPassword
{
    public sealed record ResetPasswordCommand(string Email, string Token, string Password) : ICommand<Result>;
}

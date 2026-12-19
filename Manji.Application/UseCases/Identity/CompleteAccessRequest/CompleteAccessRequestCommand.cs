using Manji.Application.Messaging;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Identity.CompleteAccessRequest
{
    public sealed record CompleteAccessRequestCommand(string Token, string Password) : ICommand<Result<Guid>>;
}

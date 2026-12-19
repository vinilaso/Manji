using Manji.Application.Messaging;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Identity.RequestAccess
{
    public record RequestAccessCommand(string Email, string Name) : ICommand<Result<AccessRequestResponse>>;
}

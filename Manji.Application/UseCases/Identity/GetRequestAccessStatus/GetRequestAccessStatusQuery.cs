using Manji.Application.Messaging;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Identity.GetRequestAccessStatus
{
    public sealed record GetRequestAccessStatusQuery(string Token) : IQuery<Result<AccessRequestStatusResponse>>;
}

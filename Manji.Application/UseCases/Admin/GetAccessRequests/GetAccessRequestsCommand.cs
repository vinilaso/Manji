using Manji.Application.Messaging;
using Manji.Application.UseCases.Identity;
using Manji.Domain.Entities.Identity;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Admin.GetAccessRequests
{
    public sealed record GetAccessRequestsCommand(AccessRequestStatus Status) : ICommand<Result<IReadOnlyList<AccessRequestResponse>>>, IAdminScopedRequest;
}

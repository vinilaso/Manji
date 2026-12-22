using Manji.Application.Messaging;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Admin.ApproveAccessRequest
{
    public sealed record ApproveAccessRequestCommand(Guid AccessRequestId) : ICommand<Result>, IAdminScopedRequest;
}

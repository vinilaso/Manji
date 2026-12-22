using Manji.Application.UseCases.Identity;
using Manji.Domain.Abstractions.Identity.Repositories;
using Manji.Domain.Entities.Identity;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Admin.GetAccessRequests
{
    internal sealed class GetAccessRequestsHandler(IAccessRequestRepository accessRequestRepository) : IRequestHandler<GetAccessRequestsCommand, Result<IReadOnlyList<AccessRequestResponse>>>
    {
        public async Task<Result<IReadOnlyList<AccessRequestResponse>>> Handle(GetAccessRequestsCommand request, CancellationToken cancellationToken)
        {
            IReadOnlyList<AccessRequest> accessRequests = await accessRequestRepository.FindAllByStatusAsync(request.Status, cancellationToken);
            return accessRequests.Select(AccessRequestResponse.From).ToList();
        }
    }
}

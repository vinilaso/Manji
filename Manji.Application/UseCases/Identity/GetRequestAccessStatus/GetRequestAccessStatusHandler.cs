using Manji.Domain.Abstractions.Identity.Repositories;
using Manji.Domain.Abstractions.Security;
using Manji.Domain.Entities.Identity;
using Manji.Domain.Errors.Identity;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Identity.GetRequestAccessStatus
{
    internal sealed class GetRequestAccessStatusHandler(
        IAccessRequestRepository repository,
        ISecureTokenGenerator tokenGenerator)
        : IRequestHandler<GetRequestAccessStatusQuery, Result<AccessRequestStatusResponse>>
    {
        public async Task<Result<AccessRequestStatusResponse>> Handle(GetRequestAccessStatusQuery request, CancellationToken cancellationToken)
        {
            string hash = tokenGenerator.Hash(request.Token);

            if (await repository.FindByTokenHashAsync(hash, cancellationToken) is not AccessRequest accessRequest)
                return AccessRequestErrors.NotFoundByToken;

            return AccessRequestStatusResponse.From(accessRequest);
        }
    }
}

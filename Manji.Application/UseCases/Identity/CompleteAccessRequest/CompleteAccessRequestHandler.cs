using Manji.Domain.Abstractions.Identity.Repositories;
using Manji.Domain.Abstractions.Identity.Services;
using Manji.Domain.Abstractions.Security;
using Manji.Domain.Entities.Identity;
using Manji.Domain.Errors.Identity;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Identity.CompleteAccessRequest
{
    internal sealed class CompleteAccessRequestHandler(
        IAccessRequestRepository accessRequestRepository,
        ISecureTokenGenerator tokenGenerator,
        IIdentityService identityService)
        : IRequestHandler<CompleteAccessRequestCommand, Result<Guid>>
    {
        public async Task<Result<Guid>> Handle(CompleteAccessRequestCommand request, CancellationToken cancellationToken)
        {
            string hash = tokenGenerator.Hash(request.Token);

            if (await accessRequestRepository.FindByTokenHashAsync(hash, cancellationToken) is not AccessRequest accessRequest)
                return AccessRequestErrors.NotFoundByToken;

            if (accessRequest.Status is not AccessRequestStatus.Approved)
                return AccessRequestErrors.NotApproved;

            return await identityService.RegisterUserAsync(accessRequest.Email, accessRequest.Name, request.Password, cancellationToken);
        }
    }
}

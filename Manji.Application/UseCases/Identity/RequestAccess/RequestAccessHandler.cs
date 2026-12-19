using Manji.Application.UseCases.Identity.RequestAccess.AccessRequestCreated;
using Manji.Domain.Abstractions.Database;
using Manji.Domain.Abstractions.Identity.Repositories;
using Manji.Domain.Abstractions.Security;
using Manji.Domain.Entities.Identity;
using Manji.Domain.Errors.Identity;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Identity.RequestAccess
{
    internal sealed class RequestAccessHandler(
        IAccessRequestRepository accessRequestRepository,
        ISecureTokenGenerator tokenGenerator,
        IPublisher publisher,
        IUnitOfWork uow,
        TimeProvider timeProvider) : IRequestHandler<RequestAccessCommand, Result<AccessRequestResponse>>
    {
        public async Task<Result<AccessRequestResponse>> Handle(RequestAccessCommand request, CancellationToken cancellationToken)
        {
            if (await accessRequestRepository.ExistsPendingByEmailAsync(request.Email, cancellationToken))
                return AccessRequestErrors.AlreadyPending;

            SecureToken token = tokenGenerator.Generate();

            AccessRequest accessRequest = AccessRequest.Create(request.Email, request.Name, token.Hash, timeProvider.GetUtcNow());

            await accessRequestRepository.AddAsync(accessRequest, cancellationToken);
            await uow.CommitChangesAsync(cancellationToken);

            await publisher.Publish(new AccessRequestCreatedEvent(accessRequest.Id, accessRequest.Email, accessRequest.Name, token.Value), cancellationToken);

            return AccessRequestResponse.From(accessRequest);
        }
    }
}

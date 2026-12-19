using Manji.Application.UseCases.Identity.RequestAccess.AccessRequestCreated;
using Manji.Application.UseCases.Identity.RequestAccess.AccessRequestTokenRenewed;
using Manji.Domain.Abstractions.Database;
using Manji.Domain.Abstractions.Identity.Repositories;
using Manji.Domain.Abstractions.Security;
using Manji.Domain.Entities.Identity;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Identity.RequestAccess
{
    internal sealed class RequestAccessHandler(
        IAccessRequestRepository accessRequestRepository,
        ISecureTokenGenerator tokenGenerator,
        IPublisher publisher,
        IUnitOfWork uow,
        TimeProvider timeProvider) : IRequestHandler<RequestAccessCommand, Result>
    {
        public async Task<Result> Handle(RequestAccessCommand request, CancellationToken cancellationToken)
        {
            SecureToken token = tokenGenerator.Generate();

            if (await accessRequestRepository.FindPendingByEmailAsync(request.Email, cancellationToken) is AccessRequest pendingRequest)
            {
                pendingRequest.RenewToken(token.Hash);
                await uow.CommitChangesAsync(cancellationToken);

                await publisher.Publish(new AccessRequestTokenRenewedEvent(pendingRequest.Id, pendingRequest.Email, pendingRequest.Name, token.Value), cancellationToken);

                return Result.Success();
            }

            AccessRequest accessRequest = AccessRequest.Create(request.Email, request.Name, token.Hash, timeProvider.GetUtcNow());

            await accessRequestRepository.AddAsync(accessRequest, cancellationToken);
            await uow.CommitChangesAsync(cancellationToken);

            await publisher.Publish(new AccessRequestCreatedEvent(accessRequest.Id, accessRequest.Email, accessRequest.Name, token.Value), cancellationToken);

            return Result.Success();
        }
    }
}

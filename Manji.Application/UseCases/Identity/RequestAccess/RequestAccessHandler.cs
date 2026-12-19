using Manji.Application.UseCases.Identity.RequestAccess.AccessRequestCreated;
using Manji.Domain.Abstractions.Database;
using Manji.Domain.Abstractions.Identity.Repositories;
using Manji.Domain.Entities.Identity;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Identity.RequestAccess
{
    internal sealed class RequestAccessHandler(
        IAccessRequestRepository accessRequestRepository,
        IPublisher publisher,
        IUnitOfWork uow) : IRequestHandler<RequestAccessCommand, Result<AccessRequestResponse>>
    {
        public async Task<Result<AccessRequestResponse>> Handle(RequestAccessCommand request, CancellationToken cancellationToken)
        {
            if (await accessRequestRepository.ExistsPendingByEmailAsync(request.Email, cancellationToken))
                return Error.Conflict("AccessRequest.EmailAlreadyRequested", "Já existe uma solicitação de acesso aberta para este e-mail.");

            AccessRequest accessRequest = new(request.Email, request.Name);

            await accessRequestRepository.AddAsync(accessRequest, cancellationToken);
            await uow.CommitChangesAsync(cancellationToken);

            await publisher.Publish(new AccessRequestCreatedEvent(accessRequest.Id, accessRequest.Email, accessRequest.Name), cancellationToken);

            return AccessRequestResponse.From(accessRequest);
        }
    }
}

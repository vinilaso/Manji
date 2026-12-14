using Manji.Domain.Abstractions.Database;
using Manji.Domain.Abstractions.Identity.Repositories;
using Manji.Domain.Entities.Identity;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Identity.RequestAccess
{
    internal sealed class RequestAccessHandler(
        IAccessRequestRepository accessRequestRepository,
        IUnitOfWork uow) : IRequestHandler<RequestAccessCommand, Result<RequestAccessResponse>>
    {
        public async Task<Result<RequestAccessResponse>> Handle(RequestAccessCommand request, CancellationToken cancellationToken)
        {
            if (await accessRequestRepository.ExistsPendingByEmailAsync(request.Email, cancellationToken))
                return Error.Conflict("AccessRequest.EmailAlreadyRequested", "Já existe uma solicitação de acesso aberta para este e-mail.");

            AccessRequest accessRequest = new(request.Email, request.Name);

            await accessRequestRepository.AddAsync(accessRequest, cancellationToken);
            await uow.CommitChangesAsync(cancellationToken);

            return RequestAccessResponse.From(accessRequest);
        }
    }
}

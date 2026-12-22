using Manji.Application.UseCases.Admin.ApproveAccessRequest.AccessRequestApproved;
using Manji.Domain.Abstractions.Database;
using Manji.Domain.Abstractions.Identity.Repositories;
using Manji.Domain.Abstractions.Security;
using Manji.Domain.Entities.Identity;
using Manji.Domain.Errors.Identity;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Admin.ApproveAccessRequest
{
    internal sealed class ApproveAccessRequestHandler(
        IAccessRequestRepository accessRequestRepository,
        ISecureTokenGenerator tokenGenerator,
        IPublisher publisher,
        IUnitOfWork uow,
        TimeProvider timeProvider) : IRequestHandler<ApproveAccessRequestCommand, Result>
    {
        public async Task<Result> Handle(ApproveAccessRequestCommand request, CancellationToken cancellationToken)
        {
            if (await accessRequestRepository.FindByIdAsync(request.AccessRequestId, cancellationToken) is not AccessRequest accessRequest)
                return AccessRequestErrors.NotFound;

            SecureToken token = tokenGenerator.Generate();
            Result approve = accessRequest.Approve(token.Hash, timeProvider.GetUtcNow());

            if (approve.IsFailure)
                return approve.Error;

            await uow.CommitChangesAsync(cancellationToken);

            await publisher.Publish(new AccessRequestApprovedNotification(accessRequest.Name, accessRequest.Email, token.Value), cancellationToken);

            return Result.Success();
        }
    }
}

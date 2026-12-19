using MediatR;

namespace Manji.Application.UseCases.Identity.RequestAccess.AccessRequestTokenRenewed
{
    internal sealed record AccessRequestTokenRenewedEvent(Guid AccessRequestId, string Email, string Name, string Token) : INotification;
}

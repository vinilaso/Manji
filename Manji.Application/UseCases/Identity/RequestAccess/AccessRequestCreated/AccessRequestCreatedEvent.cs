using MediatR;

namespace Manji.Application.UseCases.Identity.RequestAccess.AccessRequestCreated
{
    internal sealed record AccessRequestCreatedEvent(Guid AccessRequestId, string Email, string Name, string Token) : INotification;
}

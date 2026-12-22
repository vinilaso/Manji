using MediatR;

namespace Manji.Application.UseCases.Admin.ApproveAccessRequest.AccessRequestApproved
{
    public sealed record AccessRequestApprovedNotification(string Name, string Email, string Token) : INotification;
}

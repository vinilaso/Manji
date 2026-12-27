using MediatR;

namespace Manji.Application.UseCases.Identity.AddGroupMember.GroupMemberAdded
{
    internal sealed record GroupMemberAddedNotification(string UserEmail, string UserName, string AddedBy, Guid GroupId, string GroupName) : INotification;
}

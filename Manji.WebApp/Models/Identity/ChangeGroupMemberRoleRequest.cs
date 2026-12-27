using System.ComponentModel.DataAnnotations;
using Manji.Application.UseCases.Identity.ChangeGroupMemberRole;
using Manji.Domain.Entities.Identity;

namespace Manji.WebApp.Models.Identity
{
    /// <summary>
    /// Novo papel de um membro do grupo.
    /// </summary>
    /// <param name="Role">Member (membro) ou Owner (dono).</param>
    public sealed record ChangeGroupMemberRoleRequest(
        [property: Required] GroupRole? Role)
    {
        internal ChangeGroupMemberRoleCommand ToCommand(Guid groupId, Guid userId)
        {
            return new ChangeGroupMemberRoleCommand(groupId, userId, Role!.Value);
        }
    }
}

using System.ComponentModel.DataAnnotations;
using Manji.Application.UseCases.Identity.AddGroupMember;

namespace Manji.WebApp.Models.Identity
{
    /// <summary>
    /// Dados para adicionar um membro ao grupo.
    /// </summary>
    /// <param name="Email">E-mail de um usuário que já tem conta no Manji.</param>
    public sealed record AddGroupMemberRequest(
        [property: Required, EmailAddress, StringLength(256)] string Email)
    {
        internal AddGroupMemberCommand ToCommand(Guid groupId)
        {
            return new AddGroupMemberCommand(groupId, Email.Trim());
        }
    }
}

using Manji.Domain.Entities.Identity;

namespace Manji.Application.UseCases.Identity
{
    /// <summary>
    /// Membro de um grupo.
    /// </summary>
    /// <param name="UserId">ID do usuário.</param>
    /// <param name="Name">Nome do usuário.</param>
    /// <param name="Role">Papel do usuário no grupo.</param>
    /// <param name="JoinedAt">Data e hora (UTC) em que o usuário entrou no grupo.</param>
    public sealed record GroupMemberResponse(Guid UserId, string Name, GroupRole Role, DateTimeOffset JoinedAt)
    {
        internal static GroupMemberResponse From(GroupMember member)
        {
            if (member.User is not User user)
                throw new ArgumentException("O usuário do membro precisa estar carregado.", nameof(member));

            return new GroupMemberResponse(member.UserId, user.FullName, member.Role, member.JoinedAt);
        }
    }
}

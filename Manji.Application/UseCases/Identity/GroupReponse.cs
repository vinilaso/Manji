using Manji.Domain.Entities.Identity;

namespace Manji.Application.UseCases.Identity
{
    /// <summary>
    /// Grupo, com os membros.
    /// </summary>
    /// <param name="Id">ID do grupo.</param>
    /// <param name="Name">Nome do grupo.</param>
    /// <param name="Description">Descrição do grupo. Vazio quando não foi informada.</param>
    /// <param name="CreatedAt">Data e hora (UTC) em que o grupo foi criado.</param>
    /// <param name="MyRole">Seu papel no grupo.</param>
    /// <param name="Members">Membros do grupo: primeiro os donos, depois os demais, em ordem alfabética.</param>
    public sealed record GroupResponse(
        Guid Id,
        string Name,
        string? Description,
        DateTimeOffset CreatedAt,
        GroupRole MyRole,
        IReadOnlyList<GroupMemberResponse> Members)
    {
        internal static GroupResponse From(Group group, Guid viewerId)
        {
            ArgumentNullException.ThrowIfNull(group);

            GroupMember viewer = group.Members.FirstOrDefault(member => member.UserId == viewerId)
                ?? throw new ArgumentException("O usuário precisa ser membro do grupo.", nameof(viewerId));

            List<GroupMemberResponse> members = [.. group.Members
                .OrderByDescending(member => member.Role.IsOwner)
                .ThenBy(member => member.User?.FullName, StringComparer.CurrentCultureIgnoreCase)
                .Select(GroupMemberResponse.From)];

            return new GroupResponse(
                Id: group.Id,
                Name: group.Name,
                Description: group.Description,
                CreatedAt: group.CreatedAt,
                MyRole: viewer.Role,
                Members: members);
        }
    }
}

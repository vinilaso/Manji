using Manji.Domain.Abstractions.Identity.DTOs;
using Manji.Domain.Entities.Identity;

namespace Manji.Application.UseCases.Identity
{
    /// <summary>
    /// Grupo na lista dos seus grupos.
    /// </summary>
    /// <param name="Id">ID do grupo.</param>
    /// <param name="Name">Nome do grupo.</param>
    /// <param name="Description">Descrição do grupo. Vazio quando não foi informada.</param>
    /// <param name="MyRole">Seu papel no grupo.</param>
    /// <param name="MemberCount">Quantidade de membros.</param>
    /// <param name="CollectionCount">Quantidade de coleções do grupo.</param>
    public sealed record GroupSummaryResponse(
        Guid Id,
        string Name,
        string? Description,
        GroupRole MyRole,
        int MemberCount,
        int CollectionCount)
    {
        internal static GroupSummaryResponse From(GroupSummary summary)
        {
            return new GroupSummaryResponse(summary.Id, summary.Name, summary.Description, summary.Role, summary.MemberCount, summary.CollectionCount);
        }
    }
}

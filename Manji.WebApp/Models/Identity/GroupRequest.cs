using System.ComponentModel.DataAnnotations;
using Manji.Application.UseCases.Identity.CreateGroup;
using Manji.Application.UseCases.Identity.UpdateGroup;
using Manji.Domain.Entities.Identity;

namespace Manji.WebApp.Models.Identity
{
    /// <summary>
    /// Dados de um grupo.
    /// </summary>
    /// <param name="Name">Nome do grupo.</param>
    /// <param name="Description">Descrição do grupo. Opcional.</param>
    public sealed record GroupRequest(
        [property: Required, StringLength(Group.MaxNameLength, MinimumLength = 1)] string Name,
        [property: StringLength(Group.MaxDescriptionLength)] string? Description)
    {
        internal CreateGroupCommand ToCreateCommand()
        {
            return new CreateGroupCommand(Name, Description);
        }

        internal UpdateGroupCommand ToUpdateCommand(Guid groupId)
        {
            return new UpdateGroupCommand(groupId, Name, Description);
        }
    }
}

using System.ComponentModel.DataAnnotations;
using Manji.Application.UseCases.Gallery.ChangeCollectionGroup;

namespace Manji.WebApp.Models.Gallery
{
    /// <summary>
    /// Grupo para o qual a coleção vai.
    /// </summary>
    /// <param name="GroupId">ID do grupo. Você precisa ser membro dele.</param>
    public sealed record ChangeCollectionGroupRequest(
        [property: Required] Guid? GroupId)
    {
        internal ChangeCollectionGroupCommand ToCommand(Guid collectionId)
        {
            return new ChangeCollectionGroupCommand(collectionId, GroupId!.Value);
        }
    }
}

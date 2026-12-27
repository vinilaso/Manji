using System.ComponentModel.DataAnnotations;
using Manji.Application.UseCases.Gallery.CreateCollection;

namespace Manji.WebApp.Models.Gallery
{
    /// <summary>
    /// Dados para criar uma coleção.
    /// </summary>
    /// <param name="GroupId">ID do grupo da coleção. Você precisa ser membro dele.</param>
    /// <param name="Name">Nome da coleção. Precisa ser único dentro do grupo.</param>
    /// <param name="Description">Descrição da coleção. Opcional.</param>
    public sealed record CreateCollectionRequest(
        [property: Required] Guid? GroupId,
        [property: Required, StringLength(255, MinimumLength = 1)] string Name,
        [property: StringLength(2000)] string? Description)
    {
        internal CreateCollectionCommand ToCommand()
        {
            return new CreateCollectionCommand(GroupId!.Value, Name, Description);
        }
    }
}

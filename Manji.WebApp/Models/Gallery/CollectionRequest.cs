using System.ComponentModel.DataAnnotations;

namespace Manji.WebApp.Models.Gallery
{
    /// <summary>
    /// Dados de uma coleção da galeria.
    /// </summary>
    /// <param name="Name">Nome da coleção. Precisa ser único entre todas as coleções.</param>
    /// <param name="Description">Descrição da coleção. Opcional.</param>
    public sealed record CollectionRequest(
        [property: Required, StringLength(255, MinimumLength = 1)] string Name,
        [property: StringLength(2000)] string? Description);
}

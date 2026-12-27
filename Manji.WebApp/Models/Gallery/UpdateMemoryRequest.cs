using System.ComponentModel.DataAnnotations;
using Manji.Application.UseCases.Gallery.UpdateMemory;
using Manji.Domain.Entities.Gallery;

namespace Manji.WebApp.Models.Gallery
{
    /// <summary>
    /// Dados para atualizar uma memória. Os campos substituem os valores atuais.
    /// </summary>
    /// <param name="Caption">Nova legenda. Vazia ou ausente remove a legenda.</param>
    /// <param name="TrackId">ID de uma música já cadastrada no Manji. Não informe junto com DeezerTrackId.</param>
    /// <param name="DeezerTrackId">ID de uma faixa do Deezer. O Manji busca os dados da faixa e a cadastra. Não informe junto com TrackId.</param>
    public sealed record UpdateMemoryRequest(
        [property: StringLength(Memory.MaxCaptionLength)] string? Caption,
        Guid? TrackId,
        [property: StringLength(20), RegularExpression("^[0-9]+$")] string? DeezerTrackId)
    {
        internal UpdateMemoryCommand ToCommand(Guid collectionId, Guid memoryId)
        {
            return new UpdateMemoryCommand(collectionId, memoryId, TrackId, DeezerTrackId, Caption);
        }
    }
}

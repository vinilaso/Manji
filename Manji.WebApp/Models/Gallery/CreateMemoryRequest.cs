using System.ComponentModel.DataAnnotations;
using Manji.Application.UseCases.Gallery.CreateMemory;
using Manji.Domain.Entities.Gallery;

namespace Manji.WebApp.Models.Gallery
{
    /// <summary>
    /// Dados para criar uma memória.
    /// </summary>
    /// <param name="FileId">ID do arquivo enviado em POST /files. O arquivo precisa ser seu e ainda não estar em uso.</param>
    /// <param name="Caption">Legenda da memória. Opcional.</param>
    /// <param name="TrackId">ID de uma música já cadastrada no Manji. Não informe junto com DeezerTrackId.</param>
    /// <param name="DeezerTrackId">ID de uma faixa do Deezer. O Manji busca os dados da faixa e a cadastra. Não informe junto com TrackId.</param>
    public sealed record CreateMemoryRequest(
        [property: Required] Guid? FileId,
        [property: StringLength(Memory.MaxCaptionLength)] string? Caption,
        Guid? TrackId,
        [property: StringLength(20), RegularExpression("^[0-9]+$")] string? DeezerTrackId)
    {
        internal CreateMemoryCommand ToCommand(Guid collectionId)
        {
            return new CreateMemoryCommand(collectionId, FileId!.Value, Caption, TrackId, DeezerTrackId);
        }
    }
}
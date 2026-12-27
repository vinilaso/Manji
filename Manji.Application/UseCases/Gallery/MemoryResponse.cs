using Manji.Application.UseCases.Files;
using Manji.Application.UseCases.Music.DailyTracks;
using Manji.Domain.Entities.Gallery;
using Manji.Domain.Entities.Music;

namespace Manji.Application.UseCases.Gallery
{
    /// <summary>
    /// Memória da galeria: uma foto ou um vídeo, com a música vinculada.
    /// </summary>
    /// <param name="Id">ID da memória.</param>
    /// <param name="CollectionId">ID da coleção da memória.</param>
    /// <param name="Caption">Legenda da memória. Vazio quando não foi informada.</param>
    /// <param name="CreatedAt">Data e hora (UTC) em que a memória foi criada.</param>
    /// <param name="CreatedById">ID do usuário que criou a memória. Só ele pode editá-la.</param>
    /// <param name="File">Foto ou vídeo da memória.</param>
    /// <param name="Track">Música vinculada. Vazio quando a memória não tem música.</param>
    public sealed record MemoryResponse(
        Guid Id,
        Guid CollectionId,
        string? Caption,
        DateTimeOffset CreatedAt,
        Guid CreatedById,
        StoredFileResponse File,
        TrackResponse? Track)
    {
        internal static MemoryResponse From(Memory memory, Track? track)
        {
            ArgumentNullException.ThrowIfNull(memory);

            if (memory.File is null)
                throw new ArgumentException("O arquivo da memória precisa estar carregado.", nameof(memory));

            return new MemoryResponse(
                Id: memory.Id,
                CollectionId: memory.CollectionId,
                Caption: memory.Caption,
                CreatedAt: memory.CreatedAt,
                CreatedById: memory.CreatedById,
                File: StoredFileResponse.From(memory.File),
                Track: track is { Artist: Artist artist } ? TrackResponse.From(track, artist, track.Album) : null);
        }
    }
}
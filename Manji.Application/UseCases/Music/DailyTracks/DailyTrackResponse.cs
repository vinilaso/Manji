using Manji.Domain.Entities.Music;

namespace Manji.Application.UseCases.Music.DailyTracks
{
    /// <summary>
    /// Música do dia recomendada para o usuário.
    /// </summary>
    /// <param name="Track">Música recomendada.</param>
    /// <param name="Date">Dia da recomendação, no fuso de São Paulo (yyyy-MM-dd).</param>
    /// <param name="GeneratedAt">Data e hora (UTC) em que a recomendação foi gerada.</param>
    public sealed record DailyTrackResponse(TrackResponse Track, DateOnly Date, DateTimeOffset GeneratedAt)
    {
        internal static DailyTrackResponse From(DailyTrack dailyTrack, Track track, Artist artist, Album? album)
        {
            ArgumentNullException.ThrowIfNull(dailyTrack);

            return new DailyTrackResponse(
                Track: TrackResponse.From(track, artist, album),
                Date: dailyTrack.Date,
                GeneratedAt: dailyTrack.GeneratedAt);
        }
    }

    /// <summary>
    /// Música do catálogo.
    /// </summary>
    /// <param name="Id">ID da música no Manji.</param>
    /// <param name="Title">Título da música.</param>
    /// <param name="ExternalId">ID da música no Deezer. Vazio para músicas cadastradas à mão.</param>
    /// <param name="Url">Link da música no Deezer.</param>
    /// <param name="DurationInSeconds">Duração da música, em segundos.</param>
    /// <param name="PreviewUrl">URL da prévia de 30 segundos, em MP3, servida pelo Deezer.</param>
    /// <param name="Artist">Artista principal da música.</param>
    /// <param name="Album">Álbum da música. Vazio quando a música não tem álbum.</param>
    public sealed record TrackResponse(
        Guid Id,
        string Title,
        string? ExternalId,
        string? Url,
        int? DurationInSeconds,
        string? PreviewUrl,
        TrackArtistResponse Artist,
        TrackAlbumResponse? Album)
    {
        internal static TrackResponse From(Track track, Artist artist, Album? album)
        {
            ArgumentNullException.ThrowIfNull(track);
            ArgumentNullException.ThrowIfNull(artist);

            return new TrackResponse(
                Id: track.Id,
                Title: track.Title,
                ExternalId: track.ExternalId,
                Url: track.Url,
                DurationInSeconds: track.DurationInSeconds,
                PreviewUrl: track.PreviewUrl,
                Artist: new TrackArtistResponse(artist.Id, artist.Name, artist.PictureUrl),
                Album: album is null ? null : new TrackAlbumResponse(album.Id, album.Title, album.PictureUrl));
        }
    }

    /// <summary>
    /// Artista de uma música.
    /// </summary>
    /// <param name="Id">ID do artista no Manji.</param>
    /// <param name="Name">Nome do artista.</param>
    /// <param name="PictureUrl">URL da foto do artista.</param>
    public sealed record TrackArtistResponse(Guid Id, string Name, string? PictureUrl);

    /// <summary>
    /// Álbum de uma música.
    /// </summary>
    /// <param name="Id">ID do álbum no Manji.</param>
    /// <param name="Title">Título do álbum.</param>
    /// <param name="PictureUrl">URL da capa do álbum.</param>
    public sealed record TrackAlbumResponse(Guid Id, string Title, string? PictureUrl);
}

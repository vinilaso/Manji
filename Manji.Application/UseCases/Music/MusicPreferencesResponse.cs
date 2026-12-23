using Manji.Domain.Entities.Music;

namespace Manji.Application.UseCases.Music
{
    /// <summary>
    /// Preferências musicais do usuário.
    /// </summary>
    /// <param name="Artists">Artistas favoritos.</param>
    /// <param name="Genres">Gêneros favoritos.</param>
    /// <param name="UpdatedAt">Data e hora (UTC) da última alteração. Vazio se as preferências nunca foram salvas.</param>
    public sealed record MusicPreferencesResponse(
        IReadOnlyList<FavoriteArtistResponse> Artists,
        IReadOnlyList<FavoriteGenreResponse> Genres,
        DateTimeOffset? UpdatedAt)
    {
        public static readonly MusicPreferencesResponse Empty = new([], [], null);

        /// <summary>
        /// Cria a resposta a partir de preferências carregadas com os artistas e gêneros, na ordem em que foram adicionados.
        /// </summary>
        public static MusicPreferencesResponse From(MusicPreferences preferences)
        {
            ArgumentNullException.ThrowIfNull(preferences);

            return new MusicPreferencesResponse(
                Artists: [.. preferences.Artists
                    .Where(favorite => favorite.Artist is not null)
                    .OrderBy(favorite => favorite.AddedAt)
                    .Select(favorite => FavoriteArtistResponse.From(favorite.Artist!))],
                Genres: [.. preferences.Genres
                    .Where(favorite => favorite.Genre is not null)
                    .OrderBy(favorite => favorite.AddedAt)
                    .Select(favorite => FavoriteGenreResponse.From(favorite.Genre!))],
                UpdatedAt: preferences.UpdatedAt);
        }

        public static MusicPreferencesResponse From(MusicPreferences preferences, IEnumerable<Artist> artists, IEnumerable<Genre> genres)
        {
            ArgumentNullException.ThrowIfNull(preferences);

            return new MusicPreferencesResponse(
                Artists: [.. artists.Select(FavoriteArtistResponse.From)],
                Genres: [.. genres.Select(FavoriteGenreResponse.From)],
                UpdatedAt: preferences.UpdatedAt);
        }
    }

    /// <summary>
    /// Artista favorito.
    /// </summary>
    /// <param name="Id">ID do artista no Manji.</param>
    /// <param name="Name">Nome do artista.</param>
    /// <param name="ExternalId">ID do artista no catálogo. Vazio para artistas cadastrados à mão.</param>
    /// <param name="PictureUrl">URL da foto do artista. Vazio para artistas cadastrados à mão.</param>
    /// <param name="IsManual">Indica se o artista foi cadastrado à mão.</param>
    public sealed record FavoriteArtistResponse(Guid Id, string Name, string? ExternalId, string? PictureUrl, bool IsManual)
    {
        public static FavoriteArtistResponse From(Artist artist)
        {
            ArgumentNullException.ThrowIfNull(artist);
            return new(artist.Id, artist.Name, artist.ExternalId, artist.PictureUrl, artist.IsManual);
        }
    }

    /// <summary>
    /// Gênero favorito.
    /// </summary>
    /// <param name="Id">ID do gênero no Manji.</param>
    /// <param name="Title">Título do gênero.</param>
    /// <param name="ExternalId">ID do gênero no catálogo. Vazio para gêneros cadastrados à mão.</param>
    /// <param name="IsManual">Indica se o gênero foi cadastrado à mão.</param>
    public sealed record FavoriteGenreResponse(Guid Id, string Title, string? ExternalId, bool IsManual)
    {
        public static FavoriteGenreResponse From(Genre genre)
        {
            ArgumentNullException.ThrowIfNull(genre);
            return new(genre.Id, genre.Title, genre.ExternalId, genre.IsManual);
        }
    }
}

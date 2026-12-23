using System.ComponentModel.DataAnnotations;
using Manji.Application.UseCases.Music.UpdateMusicPreferences;
using Manji.Domain.Entities.Music;

namespace Manji.WebApp.Models.Music
{
    /// <summary>
    /// Novas preferências musicais. As listas enviadas substituem as atuais por completo.
    /// </summary>
    /// <param name="Artists">Artistas favoritos. Envie uma lista vazia para remover todos.</param>
    /// <param name="Genres">Gêneros favoritos. Envie uma lista vazia para remover todos.</param>
    public sealed record UpdateMusicPreferencesRequest(
        [property: Required, MaxLength(MusicPreferences.MaxArtists)] IReadOnlyList<UpdateMusicPreferencesRequest.Artist> Artists,
        [property: Required, MaxLength(MusicPreferences.MaxGenres)] IReadOnlyList<UpdateMusicPreferencesRequest.Genre> Genres)
    {
        internal UpdateMusicPreferencesCommand ToCommand()
        {
            return new UpdateMusicPreferencesCommand(
                Artists: [.. Artists.Select(artist => artist.ToCommandItem())],
                Genres: [.. Genres.Select(genre => genre.ToCommandItem())]
            );
        }

        /// <summary>
        /// Artista favorito: um do catálogo (com ID externo) ou um cadastrado à mão (só o nome).
        /// </summary>
        /// <param name="ExternalId">ID do artista no catálogo. Omita para cadastrar à mão.</param>
        /// <param name="Name">Nome do artista.</param>
        /// <param name="PictureUrl">URL da foto do artista no catálogo. Ignorada quando o artista é cadastrado à mão.</param>
        public sealed record Artist(
            [property: StringLength(64)] string? ExternalId,
            [property: Required, StringLength(255, MinimumLength = 1)] string Name,
            [property: StringLength(2048), Url] string? PictureUrl)
        {
            internal UpdateMusicPreferencesCommand.ArtistItem ToCommandItem()
            {
                return new UpdateMusicPreferencesCommand.ArtistItem(
                    ExternalId: string.IsNullOrWhiteSpace(ExternalId) ? null : ExternalId.Trim(),
                    Name: Name.Trim(),
                    PictureUrl: string.IsNullOrWhiteSpace(PictureUrl) ? null : PictureUrl.Trim()
                );
            }
        }

        /// <summary>
        /// Gênero favorito: um do catálogo (com ID externo) ou um cadastrado à mão (só o título).
        /// </summary>
        /// <param name="ExternalId">ID do gênero no catálogo. Omita para cadastrar à mão.</param>
        /// <param name="Title">Título do gênero.</param>
        public sealed record Genre(
            [property: StringLength(64)] string? ExternalId,
            [property: Required, StringLength(255, MinimumLength = 1)] string Title)
        {
            internal UpdateMusicPreferencesCommand.GenreItem ToCommandItem()
            {
                return new UpdateMusicPreferencesCommand.GenreItem(
                    ExternalId: string.IsNullOrWhiteSpace(ExternalId) ? null : ExternalId.Trim(),
                    Title: Title.Trim()
                );
            }
        }
    }
}

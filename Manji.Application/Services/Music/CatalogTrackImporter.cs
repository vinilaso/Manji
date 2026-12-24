using Manji.Domain.Abstractions.Music.Repositories;
using Manji.Domain.Abstractions.Music.Services;
using Manji.Domain.Entities.Music;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.Services.Music
{
    /// <summary>
    /// Grava no catálogo do Manji uma música vinda do catálogo externo, criando ou atualizando o artista, o álbum e a faixa.
    /// Não confirma a transação: quem chama faz o commit.
    /// </summary>
    internal sealed class CatalogTrackImporter(
        IArtistRepository artistRepository,
        IAlbumRepository albumRepository,
        ITrackRepository trackRepository,
        TimeProvider timeProvider)
    {
        public async Task<Result<ImportedTrack>> ImportAsync(CatalogTrack catalogTrack, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(catalogTrack);

            DateTimeOffset now = timeProvider.GetUtcNow();

            Result<Artist> artist = await ImportArtistAsync(catalogTrack.Artist, now, cancellationToken);

            if (artist.IsFailure)
                return artist.Error;

            Album? album = null;

            if (catalogTrack.Album is CatalogAlbum catalogAlbum)
            {
                Result<Album> importedAlbum = await ImportAlbumAsync(catalogAlbum, now, cancellationToken);

                if (importedAlbum.IsFailure)
                    return importedAlbum.Error;

                album = importedAlbum.Value;
            }

            if (await trackRepository.FindByExternalIdAsync(catalogTrack.ExternalId, cancellationToken) is Track existing)
            {
                Result refresh = existing.Refresh(catalogTrack.Title, catalogTrack.Url, catalogTrack.DurationInSeconds, catalogTrack.PreviewUrl);

                if (refresh.IsFailure)
                    return refresh.Error;

                return new ImportedTrack(existing, artist.Value, album);
            }

            Result<Track> created = Track.CreateFromCatalog(
                externalId: catalogTrack.ExternalId,
                title: catalogTrack.Title,
                url: catalogTrack.Url,
                durationInSeconds: catalogTrack.DurationInSeconds,
                previewUrl: catalogTrack.PreviewUrl,
                artistId: artist.Value.Id,
                albumId: album?.Id,
                now: now);

            if (created.IsFailure)
                return created.Error;

            await trackRepository.AddAsync(created.Value, cancellationToken);

            return new ImportedTrack(created.Value, artist.Value, album);
        }

        private async Task<Result<Artist>> ImportArtistAsync(CatalogArtist catalogArtist, DateTimeOffset now, CancellationToken cancellationToken)
        {
            IReadOnlyList<Artist> found = await artistRepository.FindByExternalIdsAsync([catalogArtist.ExternalId], cancellationToken);

            if (found is [Artist existing, ..])
            {
                Result refresh = existing.Refresh(catalogArtist.Name, catalogArtist.PictureUrl);

                if (refresh.IsFailure)
                    return refresh.Error;

                return existing;
            }

            Result<Artist> created = Artist.CreateFromCatalog(catalogArtist.ExternalId, catalogArtist.Name, catalogArtist.PictureUrl, now);

            if (created.IsFailure)
                return created.Error;

            await artistRepository.AddAsync(created.Value, cancellationToken);

            return created.Value;
        }

        private async Task<Result<Album>> ImportAlbumAsync(CatalogAlbum catalogAlbum, DateTimeOffset now, CancellationToken cancellationToken)
        {
            if (await albumRepository.FindByExternalIdAsync(catalogAlbum.ExternalId, cancellationToken) is Album existing)
            {
                Result refresh = existing.Refresh(catalogAlbum.Title, catalogAlbum.PictureUrl);

                if (refresh.IsFailure)
                    return refresh.Error;

                return existing;
            }

            Result<Album> created = Album.CreateFromCatalog(catalogAlbum.ExternalId, catalogAlbum.Title, catalogAlbum.PictureUrl, now);

            if (created.IsFailure)
                return created.Error;

            await albumRepository.AddAsync(created.Value, cancellationToken);

            return created.Value;
        }
    }

    internal sealed record ImportedTrack(Track Track, Artist Artist, Album? Album);
}

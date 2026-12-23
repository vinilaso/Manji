using Manji.Application.Abstractions.Identity;
using Manji.Domain.Abstractions.Database;
using Manji.Domain.Abstractions.Music.Repositories;
using Manji.Domain.Entities.Music;
using Manji.Domain.Errors.Identity;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Music.UpdateMusicPreferences
{
    internal sealed class UpdateMusicPreferencesHandler(
        IUserContext userContext,
        IArtistRepository artistRepository,
        IGenreRepository genreRepository,
        IMusicPreferencesRepository preferencesRepository,
        IUnitOfWork uow,
        TimeProvider timeProvider) : IRequestHandler<UpdateMusicPreferencesCommand, Result<MusicPreferencesResponse>>
    {
        public async Task<Result<MusicPreferencesResponse>> Handle(UpdateMusicPreferencesCommand request, CancellationToken cancellationToken)
        {
            if (!userContext.IsAuthenticated)
                return UserErrors.AuthenticationRequired;

            Guid userId = userContext.Id;
            DateTimeOffset now = timeProvider.GetUtcNow();

            Result<IReadOnlyList<Artist>> artists = await ResolveArtistsAsync(request.Artists, userId, now, cancellationToken);

            if (artists.IsFailure)
                return artists.Error;

            Result<IReadOnlyList<Genre>> genres = await ResolveGenresAsync(request.Genres, userId, now, cancellationToken);

            if (genres.IsFailure)
                return genres.Error;

            MusicPreferences preferences = await GetOrCreatePreferencesAsync(userId, now, cancellationToken);

            Result replace = preferences.Replace(
                artists.Value.Select(artist => artist.Id),
                genres.Value.Select(genre => genre.Id),
                now);

            if (replace.IsFailure)
                return replace.Error;

            await uow.CommitChangesAsync(cancellationToken);

            return MusicPreferencesResponse.From(preferences, artists.Value, genres.Value);
        }

        private async Task<Result<IReadOnlyList<Artist>>> ResolveArtistsAsync(
            IReadOnlyList<UpdateMusicPreferencesCommand.ArtistItem> items,
            Guid userId,
            DateTimeOffset now,
            CancellationToken cancellationToken)
        {
            List<Artist> resolved = [];

            List<UpdateMusicPreferencesCommand.ArtistItem> catalogItems = [.. items
                .Where(item => !item.IsManual)
                .DistinctBy(item => item.ExternalId)];

            Dictionary<string, Artist> catalog = (await artistRepository
                .FindByExternalIdsAsync([.. catalogItems.Select(item => item.ExternalId!)], cancellationToken))
                .ToDictionary(artist => artist.ExternalId!);

            foreach (UpdateMusicPreferencesCommand.ArtistItem item in catalogItems)
            {
                if (catalog.TryGetValue(item.ExternalId!, out Artist? existing))
                {
                    Result refresh = existing.Refresh(item.Name, item.PictureUrl);

                    if (refresh.IsFailure)
                        return refresh.Error;

                    resolved.Add(existing);
                    continue;
                }

                Result<Artist> created = Artist.CreateFromCatalog(item.ExternalId!, item.Name, item.PictureUrl, now);

                if (created.IsFailure)
                    return created.Error;

                await artistRepository.AddAsync(created.Value, cancellationToken);
                resolved.Add(created.Value);
            }

            List<string> manualNames = [.. items
                .Where(item => item.IsManual)
                .Select(item => item.Name)
                .Distinct(StringComparer.OrdinalIgnoreCase)];

            Dictionary<string, Artist> manual = (await artistRepository
                .FindManualByNamesAsync(manualNames, cancellationToken))
                .ToDictionary(artist => artist.Name, StringComparer.OrdinalIgnoreCase);

            foreach (string name in manualNames)
            {
                if (manual.TryGetValue(name, out Artist? existing))
                {
                    resolved.Add(existing);
                    continue;
                }

                Result<Artist> created = Artist.CreateManual(name, userId, now);

                if (created.IsFailure)
                    return created.Error;

                await artistRepository.AddAsync(created.Value, cancellationToken);
                resolved.Add(created.Value);
            }

            return Result.Success<IReadOnlyList<Artist>>(resolved);
        }

        private async Task<Result<IReadOnlyList<Genre>>> ResolveGenresAsync(
            IReadOnlyList<UpdateMusicPreferencesCommand.GenreItem> items,
            Guid userId,
            DateTimeOffset now,
            CancellationToken cancellationToken)
        {
            List<Genre> resolved = [];

            List<UpdateMusicPreferencesCommand.GenreItem> catalogItems = [.. items
                .Where(item => !item.IsManual)
                .DistinctBy(item => item.ExternalId)];

            List<string> manualTitles = [.. items
                .Where(item => item.IsManual)
                .Select(item => item.Title)
                .Distinct(StringComparer.OrdinalIgnoreCase)];

            Dictionary<string, Genre> byExternalId = (await genreRepository
                .FindByExternalIdsAsync([.. catalogItems.Select(item => item.ExternalId!)], cancellationToken))
                .ToDictionary(genre => genre.ExternalId!);

            List<string> titlesToFind = [.. catalogItems
                .Where(item => !byExternalId.ContainsKey(item.ExternalId!))
                .Select(item => item.Title)
                .Concat(manualTitles)
                .Distinct(StringComparer.OrdinalIgnoreCase)];

            Dictionary<string, Genre> byTitle = (await genreRepository
                .FindByTitlesAsync(titlesToFind, cancellationToken))
                .ToDictionary(genre => genre.Title, StringComparer.OrdinalIgnoreCase);

            foreach (UpdateMusicPreferencesCommand.GenreItem item in catalogItems)
            {
                if (byExternalId.TryGetValue(item.ExternalId!, out Genre? existing))
                {
                    Result refresh = existing.Refresh(item.Title);

                    if (refresh.IsFailure)
                        return refresh.Error;

                    resolved.Add(existing);
                    continue;
                }

                if (byTitle.TryGetValue(item.Title, out Genre? sameTitle))
                {
                    if (sameTitle.IsManual)
                    {
                        Result link = sameTitle.LinkToCatalog(item.ExternalId!);

                        if (link.IsFailure)
                            return link.Error;
                    }

                    resolved.Add(sameTitle);
                    continue;
                }

                Result<Genre> created = Genre.CreateFromCatalog(item.ExternalId!, item.Title, now);

                if (created.IsFailure)
                    return created.Error;

                await genreRepository.AddAsync(created.Value, cancellationToken);
                byTitle[created.Value.Title] = created.Value;
                resolved.Add(created.Value);
            }

            foreach (string title in manualTitles)
            {
                if (byTitle.TryGetValue(title, out Genre? existing))
                {
                    resolved.Add(existing);
                    continue;
                }

                Result<Genre> created = Genre.CreateManual(title, userId, now);

                if (created.IsFailure)
                    return created.Error;

                await genreRepository.AddAsync(created.Value, cancellationToken);
                byTitle[created.Value.Title] = created.Value;
                resolved.Add(created.Value);
            }

            return Result.Success<IReadOnlyList<Genre>>([.. resolved.DistinctBy(genre => genre.Id)]);
        }

        private async Task<MusicPreferences> GetOrCreatePreferencesAsync(Guid userId, DateTimeOffset now, CancellationToken cancellationToken)
        {
            if (await preferencesRepository.FindByUserIdAsync(userId, cancellationToken) is MusicPreferences existing)
                return existing;

            MusicPreferences created = MusicPreferences.Create(userId, now);
            await preferencesRepository.AddAsync(created, cancellationToken);

            return created;
        }
    }
}

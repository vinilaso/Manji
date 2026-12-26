using Manji.Application.Messaging;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Music.UpdateMusicPreferences
{
    public sealed record UpdateMusicPreferencesCommand(
        IReadOnlyList<UpdateMusicPreferencesCommand.ArtistItem> Artists,
        IReadOnlyList<UpdateMusicPreferencesCommand.GenreItem> Genres)
        : ICommand<Result<MusicPreferencesResponse>>, ILoggedUserScopedRequest
    {
        public sealed record ArtistItem(string? ExternalId, string Name, string? PictureUrl)
        {
            public bool IsManual => ExternalId is null;
        }

        public sealed record GenreItem(string? ExternalId, string Title)
        {
            public bool IsManual => ExternalId is null;
        }
    }
}

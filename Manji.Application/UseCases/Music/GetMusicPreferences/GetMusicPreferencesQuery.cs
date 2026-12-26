using Manji.Application.Messaging;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Music.GetMusicPreferences
{
    public sealed record GetMusicPreferencesQuery : IQuery<Result<MusicPreferencesResponse>>, ILoggedUserScopedRequest;
}

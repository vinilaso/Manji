using Manji.Application.Messaging;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Music.DailyTracks.GetCurrentDailyTrack
{
    public sealed record GetCurrentDailyTrackQuery : IQuery<Result<DailyTrackResponse>>, ILoggedUserScopedRequest;
}

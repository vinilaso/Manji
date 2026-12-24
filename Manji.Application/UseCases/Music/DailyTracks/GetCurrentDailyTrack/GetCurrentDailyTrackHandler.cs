using Manji.Application.Abstractions.Identity;
using Manji.Application.Services;
using Manji.Domain.Abstractions.Music.Repositories;
using Manji.Domain.Entities.Music;
using Manji.Domain.Errors.Identity;
using Manji.Domain.Errors.Music;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Music.DailyTracks.GetCurrentDailyTrack
{
    internal sealed class GetCurrentDailyTrackHandler(
        IUserContext userContext,
        IDailyTrackRepository dailyTrackRepository,
        TimeProvider timeProvider) : IRequestHandler<GetCurrentDailyTrackQuery, Result<DailyTrackResponse>>
    {
        public async Task<Result<DailyTrackResponse>> Handle(GetCurrentDailyTrackQuery request, CancellationToken cancellationToken)
        {
            if (!userContext.IsAuthenticated)
                return UserErrors.AuthenticationRequired;

            DateOnly today = AppCalendar.Today(timeProvider);

            if (await dailyTrackRepository.FindAsync(userContext.Id, today, cancellationToken) is not DailyTrack dailyTrack
                || dailyTrack.Track is not Track track
                || track.Artist is not Artist artist)
            {
                return DailyTrackErrors.NotFound;
            }

            return DailyTrackResponse.From(dailyTrack, track, artist, track.Album);
        }
    }
}

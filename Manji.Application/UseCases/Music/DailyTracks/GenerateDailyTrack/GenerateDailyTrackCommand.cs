using Manji.Application.Messaging;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Music.DailyTracks.GenerateDailyTrack
{
    /// <param name="ReplaceCurrent">Troca a música de hoje por outra, mesmo que ela já exista.</param>
    public sealed record GenerateDailyTrackCommand(bool ReplaceCurrent = false) : ICommand<Result<DailyTrackResponse>>, ILoggedUserScopedRequest;
}

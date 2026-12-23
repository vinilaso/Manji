using Manji.Application.Abstractions.Identity;
using Manji.Domain.Abstractions.Music.Repositories;
using Manji.Domain.Entities.Music;
using Manji.Domain.Errors.Identity;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Music.GetMusicPreferences
{
    internal sealed class GetMusicPreferencesHandler(
        IUserContext userContext,
        IMusicPreferencesRepository preferencesRepository) : IRequestHandler<GetMusicPreferencesQuery, Result<MusicPreferencesResponse>>
    {
        public async Task<Result<MusicPreferencesResponse>> Handle(GetMusicPreferencesQuery request, CancellationToken cancellationToken)
        {
            if (!userContext.IsAuthenticated)
                return UserErrors.AuthenticationRequired;

            if (await preferencesRepository.FindByUserIdAsync(userContext.Id, cancellationToken) is not MusicPreferences preferences)
                return MusicPreferencesResponse.Empty;

            return MusicPreferencesResponse.From(preferences);
        }
    }
}

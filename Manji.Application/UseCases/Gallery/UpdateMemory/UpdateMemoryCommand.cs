using Manji.Application.Messaging;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Gallery.UpdateMemory
{
    public sealed record UpdateMemoryCommand(Guid CollectionId, Guid MemoryId, Guid? TrackId, string? DeezerTrackId, string? Caption) 
        : ICommand<Result<MemoryResponse>>, ILoggedUserScopedRequest;
}

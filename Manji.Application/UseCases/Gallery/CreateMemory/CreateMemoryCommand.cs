using Manji.Application.Messaging;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Gallery.CreateMemory
{
    public sealed record CreateMemoryCommand(
        Guid CollectionId,
        Guid FileId,
        string? Caption,
        Guid? TrackId,
        string? DeezerTrackId) : ICommand<Result<MemoryResponse>>, ILoggedUserScopedRequest;
}
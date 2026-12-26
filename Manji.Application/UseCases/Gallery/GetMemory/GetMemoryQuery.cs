using Manji.Application.Messaging;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Gallery.GetMemory
{
    public sealed record GetMemoryQuery(Guid CollectionId, Guid MemoryId) : IQuery<Result<MemoryResponse>>, ILoggedUserScopedRequest;
}

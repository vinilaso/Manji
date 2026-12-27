using Manji.Application.Services.Gallery;
using Manji.Domain.Abstractions.Gallery.Repositories;
using Manji.Domain.Entities.Gallery;
using Manji.Domain.Errors.Gallery;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Gallery.GetMemory
{
    internal sealed class GetMemoryHandler(
        ICollectionRepository collectionRepository,
        IMemoryRepository memoryRepository,
        ICollectionAccess collectionAccess) : IRequestHandler<GetMemoryQuery, Result<MemoryResponse>>
    {
        public async Task<Result<MemoryResponse>> Handle(GetMemoryQuery request, CancellationToken cancellationToken)
        {
            if (await collectionRepository.FindByIdAsync(request.CollectionId, cancellationToken) is not Collection collection
                || !await collectionAccess.CanViewAsync(collection, cancellationToken))
                return MemoryErrors.NotFound;

            if (await memoryRepository.FindWithDetailsAsync(request.CollectionId, request.MemoryId, cancellationToken) is not Memory memory)
                return MemoryErrors.NotFound;

            return MemoryResponse.From(memory, memory.Track);
        }
    }
}
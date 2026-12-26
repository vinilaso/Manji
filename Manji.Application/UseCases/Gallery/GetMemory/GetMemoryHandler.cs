using Manji.Application.Abstractions.Identity;
using Manji.Domain.Abstractions.Gallery.Repositories;
using Manji.Domain.Entities.Gallery;
using Manji.Domain.Errors.Gallery;
using Manji.Domain.Errors.Identity;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Gallery.GetMemory
{
    internal sealed class GetMemoryHandler(IMemoryRepository memoryRepository, IUserContext userContext) : IRequestHandler<GetMemoryQuery, Result<MemoryResponse>>
    {
        public async Task<Result<MemoryResponse>> Handle(GetMemoryQuery request, CancellationToken cancellationToken)
        {
            if (!userContext.IsAuthenticated)
                return UserErrors.AuthenticationRequired;

            if (await memoryRepository.FindWithDetailsAsync(request.CollectionId, request.MemoryId, cancellationToken) is not Memory memory)
                return MemoryErrors.NotFound;

            return MemoryResponse.From(memory, memory.Track);
        }
    }
}

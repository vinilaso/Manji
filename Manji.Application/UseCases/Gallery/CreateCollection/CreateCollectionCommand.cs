using Manji.Application.Messaging;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Gallery.CreateCollection
{
    public sealed record CreateCollectionCommand(Guid GroupId, string Name, string? Description)
        : ICommand<Result<Guid>>, ILoggedUserScopedRequest;
}

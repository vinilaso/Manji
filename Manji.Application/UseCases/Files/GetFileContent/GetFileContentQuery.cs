using Manji.Application.Messaging;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Files.GetFileContent
{
    public sealed record GetFileContentQuery(Guid FileId) : IQuery<Result<FileContent>>, ILoggedUserScopedRequest;
}
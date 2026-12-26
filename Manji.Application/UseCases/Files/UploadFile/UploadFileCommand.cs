using Manji.Application.Messaging;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Files.UploadFile
{
    public sealed record UploadFileCommand(Stream Content, string FileName) : ICommand<Result<StoredFileResponse>>, ILoggedUserScopedRequest;
}
using Manji.Application.Abstractions.Files;
using Manji.Application.UseCases.Files;
using Manji.Application.UseCases.Files.GetFileContent;
using Manji.Application.UseCases.Files.UploadFile;
using Manji.Domain.Patterns.Results;
using Manji.WebApp.Endpoints.Abstractions;
using Manji.WebApp.Extensions;
using Manji.WebApp.OpenApi;
using Manji.WebApp.OpenApi.Extensions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

namespace Manji.WebApp.Endpoints
{
    internal sealed class FileEndpoints : IEndpointGroup
    {
        private const long MultipartOverheadInBytes = 1024 * 1024;

        public void Map(IEndpointRouteBuilder builder)
        {
            long maxUploadSize = builder.ServiceProvider.GetRequiredService<IFileUploadLimits>().MaxUploadSizeBytes + MultipartOverheadInBytes;

            RouteGroupBuilder group = builder.MapGroup("files")
                .RequireAuthorization()
                .WithTags(ApiTags.Files);

            group
                .MapPost(string.Empty, UploadFile)
                .WithName(nameof(UploadFile))
                .DisableAntiforgery()
                .WithMetadata(new RequestSizeLimitAttribute(maxUploadSize))
                .WithMetadata(new RequestFormLimitsAttribute { MultipartBodyLengthLimit = maxUploadSize })
                .WithSummary("Enviar um arquivo")
                .WithDescription(
                    "Recebe uma foto (JPEG, PNG, WebP ou HEIC) ou um vídeo (MP4, MOV ou WebM) no campo \"file\" de um formulário " +
                    "multipart/form-data. O formato é conferido pelo conteúdo, não pela extensão. O arquivo fica temporário até ser " +
                    "usado por uma memória ou outra funcionalidade; arquivos temporários sem uso são apagados depois de 24 horas.")
                .Accepts<IFormFile>("multipart/form-data")
                .ProducesWithDescription<StoredFileResponse>(StatusCodes.Status201Created,
                    "Arquivo recebido. O corpo traz o ID para usar o arquivo.")
                .ProducesProblemWithDescription(StatusCodes.Status400BadRequest,
                    "Arquivo ausente, vazio, de formato não aceito ou maior que o limite do tipo.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status413PayloadTooLarge,
                    "A requisição passa do tamanho máximo aceito.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");

            group
                .MapGet("{id:guid}", GetFile)
                .WithName(nameof(GetFile))
                .WithSummary("Baixar ou exibir um arquivo")
                .WithDescription(
                    "Devolve o conteúdo do arquivo, com suporte a requisições parciais (Range) para os vídeos poderem avançar. " +
                    "Arquivos temporários só são visíveis para quem os enviou.")
                .Produces(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status206PartialContent)
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status404NotFound,
                    "O arquivo não existe ou não está disponível para o usuário.");
        }

        private static async Task<IResult> UploadFile(IFormFile? file, IMediator mediator, CancellationToken cancellationToken)
        {
            if (file is null)
                return TypedResults.Problem(statusCode: StatusCodes.Status400BadRequest, detail: "Envie o arquivo no campo \"file\".");

            await using Stream content = file.OpenReadStream();

            Result<StoredFileResponse> result = await mediator.Send(new UploadFileCommand(content, file.FileName), cancellationToken);

            return result.ToHttpResult(onSuccess: response => TypedResults.Created(response.Url, response));
        }

        private static async Task<IResult> GetFile([FromRoute] Guid id, IMediator mediator, CancellationToken cancellationToken)
        {
            Result<FileContent> result = await mediator.Send(new GetFileContentQuery(id), cancellationToken);

            return result.ToHttpResult(onSuccess: file =>
            {
                return TypedResults.File(
                    file.Content,
                    contentType: file.ContentType,
                    lastModified: file.LastModified,
                    entityTag: new EntityTagHeaderValue($"\"{file.Sha256}\""),
                    enableRangeProcessing: true);
            });
        }
    }
}
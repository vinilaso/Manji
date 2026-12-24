using Manji.Application.UseCases.Gallery;
using Manji.Application.UseCases.Gallery.CreateCollection;
using Manji.Application.UseCases.Gallery.GetCollection;
using Manji.Application.UseCases.Gallery.UpdateCollection;
using Manji.Domain.Patterns.Results;
using Manji.WebApp.Endpoints.Abstractions;
using Manji.WebApp.Extensions;
using Manji.WebApp.Models.Gallery;
using Manji.WebApp.OpenApi;
using Manji.WebApp.OpenApi.Extensions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Manji.WebApp.Endpoints
{
    public sealed class GalleryEndpoints : IEndpointGroup
    {
        public void Map(IEndpointRouteBuilder builder)
        {
            RouteGroupBuilder group = builder.MapGroup("gallery")
                .RequireAuthorization()
                .WithTags(ApiTags.Gallery);

            group
                .MapPost("collections", CreateCollection)
                .WithName(nameof(CreateCollection))
                .WithSummary("Criar uma coleção")
                .WithDescription(
                    "Cria uma coleção na galeria, com o usuário autenticado como autor. " +
                    "O nome precisa ser único entre todas as coleções. " +
                    "A resposta não tem corpo; o endereço da coleção criada vem no cabeçalho Location.")
                .ProducesWithDescription(StatusCodes.Status201Created,
                    "Coleção criada. O cabeçalho Location traz o endereço dela.")
                .ProducesProblemWithDescription(StatusCodes.Status400BadRequest,
                    "Dados inválidos: nome ausente ou com mais de 255 caracteres, ou descrição com mais de 2000 caracteres.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status409Conflict,
                    "Já existe uma coleção com este nome.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");

            group
                .MapGet("collections/{id:guid}", GetCollection)
                .WithName(nameof(GetCollection))
                .WithSummary("Consultar uma coleção")
                .WithDescription("Retorna os dados da coleção com o ID informado, com o usuário que a criou.")
                .ProducesWithDescription<CollectionResponse>(StatusCodes.Status200OK,
                    "Coleção encontrada.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status404NotFound,
                    "Não existe coleção com o ID informado.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");

            group
                .MapPut("collections/{id:guid}", UpdateCollection)
                .WithName(nameof(UpdateCollection))
                .WithSummary("Atualizar uma coleção")
                .WithDescription(
                    "Substitui o nome e a descrição da coleção com o ID informado. " +
                    "Enviar a descrição vazia ou omiti-la remove a descrição atual.")
                .ProducesWithDescription<CollectionResponse>(StatusCodes.Status200OK,
                    "Coleção atualizada. O corpo traz os dados como ficaram.")
                .ProducesProblemWithDescription(StatusCodes.Status400BadRequest,
                    "Dados inválidos: nome ausente ou com mais de 255 caracteres, ou descrição com mais de 2000 caracteres.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status404NotFound,
                    "Não existe coleção com o ID informado.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");
        }

        private static async Task<IResult> CreateCollection([FromBody]CollectionRequest request, IMediator mediator, CancellationToken cancellationToken)
        {
            CreateCollectionCommand command = new(request.Name, request.Description);
            Result<Guid> result = await mediator.Send(command, cancellationToken);

            return result.ToHttpResult(onSuccess: guid => TypedResults.Created($"/gallery/collections/{guid}"));
        }

        /// <param name="id">ID da coleção.</param>
        private static async Task<IResult> GetCollection([FromRoute]Guid id, IMediator mediator, CancellationToken cancellationToken)
        {
            GetCollectionQuery query = new(id);
            Result<CollectionResponse> result = await mediator.Send(query, cancellationToken);

            return result.ToHttpResult(onSuccess: TypedResults.Ok);
        }

        /// <param name="id">ID da coleção.</param>
        private static async Task<IResult> UpdateCollection([FromRoute]Guid id, [FromBody]CollectionRequest request, IMediator mediator, CancellationToken cancellationToken)
        {
            UpdateCollectionCommand command = new(id, request.Name, request.Description);
            Result<CollectionResponse> result = await mediator.Send(command, cancellationToken);

            return result.ToHttpResult(onSuccess: TypedResults.Ok);
        }
    }
}

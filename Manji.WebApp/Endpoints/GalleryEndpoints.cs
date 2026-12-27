using Manji.Application.UseCases.Gallery;
using Manji.Application.UseCases.Gallery.GetCollection;
using Manji.Application.UseCases.Gallery.GetUngroupedCollections;
using Manji.Application.UseCases.Gallery.GetMemory;
using Manji.Application.UseCases.Gallery.SearchCollections;
using Manji.Application.UseCases.Gallery.UpdateCollection;
using Manji.Application.UseCases.Gallery.UpdateMemory;
using Manji.Domain.Abstractions.Pagination;
using Manji.Domain.Patterns.Results;
using Manji.WebApp.Endpoints.Abstractions;
using Manji.WebApp.Extensions;
using Manji.WebApp.Models.Gallery;
using Manji.WebApp.Models.Pagination;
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
                .MapGet("collections", SearchCollections)
                .WithName(nameof(SearchCollections))
                .WithSummary("Buscar coleções")
                .WithDescription(
                    "Lista, paginadas, as coleções dos grupos de que você participa e, sem grupo, as que você criou (ou todas, para o admin), " +
                    "com as miniaturas das até 4 fotos mais recentes de cada uma. " +
                    "Filtros opcionais: text procura no nome e na descrição; groupId limita a um grupo; from e to (yyyy-MM-dd, no fuso de São Paulo) " +
                    "limitam o dia de criação, com os dois dias incluídos; order define a ordem pela data de criação " +
                    "(Ascending ou Descending, padrão Descending). page começa em 1, e pageSize vai de 1 a 100 (padrão 20).")
                .ProducesWithDescription<PagedResult<CollectionThumbnailResponse>>(StatusCodes.Status200OK,
                    "Página de coleções. Vem com a lista vazia quando nenhuma coleção atende aos filtros.")
                .ProducesProblemWithDescription(StatusCodes.Status400BadRequest,
                    "Parâmetro inválido: data fora do formato yyyy-MM-dd ou ordem diferente de Ascending e Descending.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");

            group
                .MapPost("collections", CreateCollection)
                .WithName(nameof(CreateCollection))
                .WithSummary("Criar uma coleção")
                .WithDescription(
                    "Cria uma coleção no grupo informado, com o usuário autenticado como autor. " +
                    "É preciso ser membro do grupo, e o nome precisa ser único dentro dele. " +
                    "A resposta não tem corpo; o endereço da coleção criada vem no cabeçalho Location.")
                .ProducesWithDescription(StatusCodes.Status201Created,
                    "Coleção criada. O cabeçalho Location traz o endereço dela.")
                .ProducesProblemWithDescription(StatusCodes.Status400BadRequest,
                    "Dados inválidos: grupo ausente, nome ausente ou com mais de 255 caracteres, ou descrição com mais de 2000 caracteres.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status404NotFound,
                    "O grupo não existe ou você não faz parte dele.")
                .ProducesProblemWithDescription(StatusCodes.Status409Conflict,
                    "Já existe uma coleção com este nome no grupo.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");

            group
                .MapGet("collections/{id:guid}", GetCollection)
                .WithName(nameof(GetCollection))
                .WithSummary("Consultar uma coleção")
                .WithDescription("Retorna os dados da coleção com o ID informado, com o usuário que a criou, o grupo e as memórias.")
                .ProducesWithDescription<CollectionResponse>(StatusCodes.Status200OK,
                    "Coleção encontrada.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status404NotFound,
                    "A coleção não existe ou você não tem acesso a ela.")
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
                .ProducesProblemWithDescription(StatusCodes.Status403Forbidden,
                    "Você pode ver a coleção, mas não alterá-la.")
                .ProducesProblemWithDescription(StatusCodes.Status404NotFound,
                    "A coleção não existe ou você não tem acesso a ela.")
                .ProducesProblemWithDescription(StatusCodes.Status409Conflict,
                    "Já existe uma coleção com este nome no grupo.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");

            group
                .MapPost("collections/{collectionId:guid}/memories", CreateMemory)
                .WithName(nameof(CreateMemory))
                .WithSummary("Criar uma memória")
                .WithDescription(
                    "Cria uma memória na coleção a partir de um arquivo enviado em POST /files, com legenda e música opcionais. " +
                    "A música pode ser uma já cadastrada no Manji (trackId) ou uma faixa do Deezer (deezerTrackId), " +
                    "que o Manji busca no Deezer e cadastra. Informe no máximo uma das duas. " +
                    "O arquivo precisa ter sido enviado pelo usuário autenticado e não pode estar em uso por outra memória.")
                .ProducesWithDescription<MemoryResponse>(StatusCodes.Status201Created,
                    "Memória criada.")
                .ProducesProblemWithDescription(StatusCodes.Status400BadRequest,
                    "Dados inválidos: arquivo ausente, legenda longa demais, ID do Deezer inválido ou as duas músicas informadas.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status403Forbidden,
                    "O arquivo foi enviado por outro usuário, ou você pode ver a coleção, mas não alterá-la.")
                .ProducesProblemWithDescription(StatusCodes.Status404NotFound,
                    "A coleção (ou você não tem acesso a ela), o arquivo, a música do Manji ou a faixa do Deezer não foram encontrados.")
                .ProducesProblemWithDescription(StatusCodes.Status409Conflict,
                    "O arquivo já está em uso por outra memória.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.")
                .ProducesProblemWithDescription(StatusCodes.Status502BadGateway,
                    "O Deezer está indisponível no momento.");

            group
                .MapGet("collections/{collectionId:guid}/memories/{id:guid}", GetMemory)
                .WithName(nameof(GetMemory))
                .WithSummary("Consultar uma memória")
                .WithDescription(
                    "Retorna a memória com o ID informado, da coleção informada, com o arquivo e a música vinculada " +
                    "(artista e álbum). O conteúdo da foto ou do vídeo é lido pelo endereço em file.url.")
                .ProducesWithDescription<MemoryResponse>(StatusCodes.Status200OK,
                    "Memória encontrada.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status404NotFound,
                    "Não existe memória com o ID informado nesta coleção, ou você não tem acesso à coleção.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");

            group
                .MapPut("collections/{collectionId:guid}/memories/{id:guid}", UpdateMemory)
                .WithName(nameof(UpdateMemory))
                .WithSummary("Atualizar uma memória")
                .WithDescription(
                    "Substitui a legenda e a música da memória com o ID informado. " +
                    "A música pode ser uma já cadastrada no Manji (trackId) ou uma faixa do Deezer (deezerTrackId), " +
                    "que o Manji busca no Deezer e cadastra. Informe no máximo uma das duas; omitir as duas remove a música. " +
                    "Enviar a legenda vazia ou omiti-la remove a legenda. O arquivo da memória não muda. " +
                    "Só quem criou a memória pode atualizá-la.")
                .ProducesWithDescription<MemoryResponse>(StatusCodes.Status200OK,
                    "Memória atualizada. O corpo traz os dados como ficaram.")
                .ProducesProblemWithDescription(StatusCodes.Status400BadRequest,
                    "Dados inválidos: legenda longa demais, ID do Deezer inválido ou as duas músicas informadas.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status403Forbidden,
                    "A memória foi criada por outro usuário, ou você pode ver a coleção, mas não alterá-la.")
                .ProducesProblemWithDescription(StatusCodes.Status404NotFound,
                    "A memória não existe nesta coleção, você não tem acesso à coleção, ou a música do Manji ou a faixa do Deezer não foram encontradas.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.")
                .ProducesProblemWithDescription(StatusCodes.Status502BadGateway,
                    "O Deezer está indisponível no momento.");

            group
                .MapGet("collections/ungrouped", GetUngroupedCollections)
                .WithName(nameof(GetUngroupedCollections))
                .WithSummary("Listar coleções sem grupo")
                .WithDescription(
                    "Lista, das mais recentes para as mais antigas, as coleções criadas antes dos grupos que ainda não foram associadas a um: " +
                    "as do usuário autenticado ou, para o admin, todas. Use PUT /gallery/collections/{id}/group para associá-las.")
                .ProducesWithDescription<IReadOnlyList<CollectionThumbnailResponse>>(StatusCodes.Status200OK,
                    "Coleções sem grupo. A lista vem vazia quando todas já foram associadas.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");

            group
                .MapPut("collections/{id:guid}/group", ChangeCollectionGroup)
                .WithName(nameof(ChangeCollectionGroup))
                .WithSummary("Associar ou mover uma coleção de grupo")
                .WithDescription(
                    "Associa ao grupo informado uma coleção sem grupo, ou move a coleção do grupo atual para ele. " +
                    "Sem grupo: quem criou a coleção ou o admin pode associar. Com grupo: um dono do grupo atual, ou quem criou a coleção, se ainda for membro dele. " +
                    "Em todos os casos, é preciso ser membro do grupo de destino, e o nome da coleção precisa estar livre nele.")
                .ProducesWithDescription<CollectionResponse>(StatusCodes.Status200OK,
                    "Coleção no grupo novo. O corpo traz os dados como ficaram.")
                .ProducesProblemWithDescription(StatusCodes.Status400BadRequest,
                    "Dados inválidos: grupo ausente, ou a coleção já está neste grupo.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status403Forbidden,
                    "Você pode ver a coleção, mas não pode trocar o grupo dela.")
                .ProducesProblemWithDescription(StatusCodes.Status404NotFound,
                    "A coleção não existe ou você não tem acesso a ela, ou o grupo de destino não existe ou você não faz parte dele.")
                .ProducesProblemWithDescription(StatusCodes.Status409Conflict,
                    "O grupo de destino já tem uma coleção com este nome.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");
        }

        private static async Task<IResult> GetUngroupedCollections(IMediator mediator, CancellationToken cancellationToken)
        {
            Result<IReadOnlyList<CollectionThumbnailResponse>> result = await mediator.Send(new GetUngroupedCollectionsQuery(), cancellationToken);
            return result.ToHttpResult(onSuccess: TypedResults.Ok);
        }

        private static async Task<IResult> ChangeCollectionGroup([FromRoute] Guid id, [FromBody] ChangeCollectionGroupRequest request, IMediator mediator, CancellationToken cancellationToken)
        {
            Result<CollectionResponse> result = await mediator.Send(request.ToCommand(id), cancellationToken);
            return result.ToHttpResult(onSuccess: TypedResults.Ok);
        }

        private static async Task<IResult> SearchCollections(
            [AsParameters] CollectionFilterParameters filter,
            [AsParameters] PaginationParameters pagination,
            IMediator mediator,
            CancellationToken cancellationToken)
        {
            SearchCollectionsQuery query = new(filter.ToFilter(), pagination.ToPageRequest());
            Result<PagedResult<CollectionThumbnailResponse>> result = await mediator.Send(query, cancellationToken);

            return result.ToHttpResult(onSuccess: TypedResults.Ok);
        }

        private static async Task<IResult> CreateCollection([FromBody] CreateCollectionRequest request, IMediator mediator, CancellationToken cancellationToken)
        {
            Result<Guid> result = await mediator.Send(request.ToCommand(), cancellationToken);

            return result.ToHttpResult(onSuccess: guid => TypedResults.Created($"/gallery/collections/{guid}"));
        }

        private static async Task<IResult> GetCollection([FromRoute]Guid id, IMediator mediator, CancellationToken cancellationToken)
        {
            GetCollectionQuery query = new(id);
            Result<CollectionResponse> result = await mediator.Send(query, cancellationToken);

            return result.ToHttpResult(onSuccess: TypedResults.Ok);
        }

        private static async Task<IResult> UpdateCollection([FromRoute]Guid id, [FromBody]CollectionRequest request, IMediator mediator, CancellationToken cancellationToken)
        {
            UpdateCollectionCommand command = new(id, request.Name, request.Description);
            Result<CollectionResponse> result = await mediator.Send(command, cancellationToken);

            return result.ToHttpResult(onSuccess: TypedResults.Ok);
        }

        private static async Task<IResult> GetMemory([FromRoute] Guid collectionId, [FromRoute] Guid id, IMediator mediator, CancellationToken cancellationToken)
        {
            GetMemoryQuery query = new(collectionId, id);
            Result<MemoryResponse> result = await mediator.Send(query, cancellationToken);

            return result.ToHttpResult(onSuccess: TypedResults.Ok);
        }

        private static async Task<IResult> UpdateMemory(
            [FromRoute] Guid collectionId,
            [FromRoute] Guid id,
            [FromBody] UpdateMemoryRequest request,
            IMediator mediator,
            CancellationToken cancellationToken)
        {
            Result<MemoryResponse> result = await mediator.Send(request.ToCommand(collectionId, id), cancellationToken);

            return result.ToHttpResult(onSuccess: TypedResults.Ok);
        }

        private static async Task<IResult> CreateMemory(
            [FromRoute] Guid collectionId,
            [FromBody] CreateMemoryRequest request,
            IMediator mediator,
            CancellationToken cancellationToken)
        {
            Result<MemoryResponse> result = await mediator.Send(request.ToCommand(collectionId), cancellationToken);

            return result.ToHttpResult(onSuccess: memory =>
                TypedResults.Created($"/gallery/collections/{collectionId}/memories/{memory.Id}", memory));
        }
    }
}

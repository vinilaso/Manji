using Manji.Application.UseCases.Identity;
using Manji.Application.UseCases.Identity.DeleteGroup;
using Manji.Application.UseCases.Identity.GetGroup;
using Manji.Application.UseCases.Identity.GetMyGroups;
using Manji.Application.UseCases.Identity.RemoveGroupMember;
using Manji.Domain.Patterns.Results;
using Manji.WebApp.Endpoints.Abstractions;
using Manji.WebApp.Extensions;
using Manji.WebApp.Models.Identity;
using Manji.WebApp.OpenApi;
using Manji.WebApp.OpenApi.Extensions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Manji.WebApp.Endpoints
{
    internal sealed class GroupEndpoints : IEndpointGroup
    {
        public void Map(IEndpointRouteBuilder builder)
        {
            RouteGroupBuilder group = builder.MapGroup("groups")
                .RequireAuthorization()
                .WithTags(ApiTags.Groups);

            group
                .MapGet(string.Empty, GetMyGroups)
                .WithName(nameof(GetMyGroups))
                .WithSummary("Listar meus grupos")
                .WithDescription("Lista, em ordem alfabética, os grupos de que o usuário autenticado participa, com o papel dele e as quantidades de membros e de coleções.")
                .ProducesWithDescription<IReadOnlyList<GroupSummaryResponse>>(StatusCodes.Status200OK,
                    "Grupos do usuário. A lista vem vazia quando ele ainda não participa de nenhum.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");

            group
                .MapPost(string.Empty, CreateGroup)
                .WithName(nameof(CreateGroup))
                .WithSummary("Criar um grupo")
                .WithDescription(
                    "Cria um grupo com o usuário autenticado como primeiro dono. " +
                    "A resposta não tem corpo; o endereço do grupo criado vem no cabeçalho Location.")
                .ProducesWithDescription(StatusCodes.Status201Created,
                    "Grupo criado. O cabeçalho Location traz o endereço dele.")
                .ProducesProblemWithDescription(StatusCodes.Status400BadRequest,
                    "Dados inválidos: nome ausente ou com mais de 100 caracteres, ou descrição com mais de 1000 caracteres.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");

            group
                .MapGet("{id:guid}", GetGroup)
                .WithName(nameof(GetGroup))
                .WithSummary("Consultar um grupo")
                .WithDescription("Retorna o grupo com os membros: primeiro os donos, depois os demais, em ordem alfabética. Só membros do grupo podem consultá-lo.")
                .ProducesWithDescription<GroupResponse>(StatusCodes.Status200OK,
                    "Grupo encontrado.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status404NotFound,
                    "O grupo não existe ou você não faz parte dele.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");

            group
                .MapPut("{id:guid}", UpdateGroup)
                .WithName(nameof(UpdateGroup))
                .WithSummary("Atualizar um grupo")
                .WithDescription(
                    "Substitui o nome e a descrição do grupo. Enviar a descrição vazia ou omiti-la remove a descrição atual. " +
                    "Só donos do grupo podem atualizá-lo.")
                .ProducesWithDescription<GroupResponse>(StatusCodes.Status200OK,
                    "Grupo atualizado. O corpo traz os dados como ficaram.")
                .ProducesProblemWithDescription(StatusCodes.Status400BadRequest,
                    "Dados inválidos: nome ausente ou com mais de 100 caracteres, ou descrição com mais de 1000 caracteres.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status403Forbidden,
                    "Você é membro do grupo, mas não é dono.")
                .ProducesProblemWithDescription(StatusCodes.Status404NotFound,
                    "O grupo não existe ou você não faz parte dele.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");

            group
                .MapDelete("{id:guid}", DeleteGroup)
                .WithName(nameof(DeleteGroup))
                .WithSummary("Excluir um grupo")
                .WithDescription("Exclui o grupo e as participações nele. Só donos podem excluir, e só um grupo sem coleções.")
                .ProducesWithDescription(StatusCodes.Status204NoContent,
                    "Grupo excluído.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status403Forbidden,
                    "Você é membro do grupo, mas não é dono.")
                .ProducesProblemWithDescription(StatusCodes.Status404NotFound,
                    "O grupo não existe ou você não faz parte dele.")
                .ProducesProblemWithDescription(StatusCodes.Status409Conflict,
                    "O grupo ainda tem coleções. Mova-as para outro grupo antes de excluir.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");

            group
                .MapPost("{id:guid}/members", AddGroupMember)
                .WithName(nameof(AddGroupMember))
                .WithSummary("Adicionar um membro")
                .WithDescription(
                    "Adiciona ao grupo, como membro comum, o usuário com o e-mail informado. A pessoa precisa já ter conta no Manji. " +
                    "Só donos do grupo podem adicionar membros.")
                .ProducesWithDescription<GroupResponse>(StatusCodes.Status200OK,
                    "Membro adicionado. O corpo traz o grupo com a lista de membros atualizada.")
                .ProducesProblemWithDescription(StatusCodes.Status400BadRequest,
                    "Dados inválidos: e-mail ausente, mal formatado ou longo demais.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status403Forbidden,
                    "Você é membro do grupo, mas não é dono.")
                .ProducesProblemWithDescription(StatusCodes.Status404NotFound,
                    "O grupo não existe ou você não faz parte dele, ou não há conta no Manji com este e-mail.")
                .ProducesProblemWithDescription(StatusCodes.Status409Conflict,
                    "Este usuário já faz parte do grupo.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");

            group
                .MapPut("{id:guid}/members/{userId:guid}", ChangeGroupMemberRole)
                .WithName(nameof(ChangeGroupMemberRole))
                .WithSummary("Mudar o papel de um membro")
                .WithDescription(
                    "Torna o membro dono (Owner) ou membro comum (Member). O grupo precisa ter sempre pelo menos um dono. " +
                    "Só donos do grupo podem mudar papéis.")
                .ProducesWithDescription<GroupResponse>(StatusCodes.Status200OK,
                    "Papel alterado. O corpo traz o grupo com a lista de membros atualizada.")
                .ProducesProblemWithDescription(StatusCodes.Status400BadRequest,
                    "Dados inválidos: papel ausente ou diferente de Member e Owner.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status403Forbidden,
                    "Você é membro do grupo, mas não é dono.")
                .ProducesProblemWithDescription(StatusCodes.Status404NotFound,
                    "O grupo não existe, você não faz parte dele, ou o usuário informado não é membro.")
                .ProducesProblemWithDescription(StatusCodes.Status409Conflict,
                    "A mudança deixaria o grupo sem nenhum dono.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");

            group
                .MapDelete("{id:guid}/members/{userId:guid}", RemoveGroupMember)
                .WithName(nameof(RemoveGroupMember))
                .WithSummary("Remover um membro ou sair do grupo")
                .WithDescription(
                    "Remove o membro do grupo. Donos removem qualquer membro; um membro comum só pode remover a si mesmo, ou seja, sair do grupo. " +
                    "O último dono não pode sair nem ser removido.")
                .ProducesWithDescription(StatusCodes.Status204NoContent,
                    "Membro removido.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status403Forbidden,
                    "Você não é dono e tentou remover outra pessoa.")
                .ProducesProblemWithDescription(StatusCodes.Status404NotFound,
                    "O grupo não existe, você não faz parte dele, ou o usuário informado não é membro.")
                .ProducesProblemWithDescription(StatusCodes.Status409Conflict,
                    "O membro é o último dono do grupo. Torne outro membro dono antes.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");
        }

        private static async Task<IResult> GetMyGroups(IMediator mediator, CancellationToken cancellationToken)
        {
            Result<IReadOnlyList<GroupSummaryResponse>> result = await mediator.Send(new GetMyGroupsQuery(), cancellationToken);
            return result.ToHttpResult(onSuccess: TypedResults.Ok);
        }

        private static async Task<IResult> CreateGroup([FromBody] GroupRequest request, IMediator mediator, CancellationToken cancellationToken)
        {
            Result<Guid> result = await mediator.Send(request.ToCreateCommand(), cancellationToken);
            return result.ToHttpResult(onSuccess: id => TypedResults.Created($"/groups/{id}"));
        }

        private static async Task<IResult> GetGroup([FromRoute] Guid id, IMediator mediator, CancellationToken cancellationToken)
        {
            Result<GroupResponse> result = await mediator.Send(new GetGroupQuery(id), cancellationToken);
            return result.ToHttpResult(onSuccess: TypedResults.Ok);
        }

        private static async Task<IResult> UpdateGroup([FromRoute] Guid id, [FromBody] GroupRequest request, IMediator mediator, CancellationToken cancellationToken)
        {
            Result<GroupResponse> result = await mediator.Send(request.ToUpdateCommand(id), cancellationToken);
            return result.ToHttpResult(onSuccess: TypedResults.Ok);
        }

        private static async Task<IResult> DeleteGroup([FromRoute] Guid id, IMediator mediator, CancellationToken cancellationToken)
        {
            Result result = await mediator.Send(new DeleteGroupCommand(id), cancellationToken);
            return result.ToHttpResult(onSuccess: () => TypedResults.NoContent());
        }

        private static async Task<IResult> AddGroupMember([FromRoute] Guid id, [FromBody] AddGroupMemberRequest request, IMediator mediator, CancellationToken cancellationToken)
        {
            Result<GroupResponse> result = await mediator.Send(request.ToCommand(id), cancellationToken);
            return result.ToHttpResult(onSuccess: TypedResults.Ok);
        }

        private static async Task<IResult> ChangeGroupMemberRole(
            [FromRoute] Guid id,
            [FromRoute] Guid userId,
            [FromBody] ChangeGroupMemberRoleRequest request,
            IMediator mediator,
            CancellationToken cancellationToken)
        {
            Result<GroupResponse> result = await mediator.Send(request.ToCommand(id, userId), cancellationToken);
            return result.ToHttpResult(onSuccess: TypedResults.Ok);
        }

        private static async Task<IResult> RemoveGroupMember([FromRoute] Guid id, [FromRoute] Guid userId, IMediator mediator, CancellationToken cancellationToken)
        {
            Result result = await mediator.Send(new RemoveGroupMemberCommand(id, userId), cancellationToken);
            return result.ToHttpResult(onSuccess: () => TypedResults.NoContent());
        }
    }
}

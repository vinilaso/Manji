using Manji.Application.UseCases.Identity;
using Manji.Domain.Patterns.Results;
using Manji.WebApp.Endpoints.Abstractions;
using Manji.WebApp.Extensions;
using Manji.WebApp.Models.Admin;
using Manji.WebApp.OpenApi;
using Manji.WebApp.OpenApi.Extensions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Manji.WebApp.Endpoints
{
    public sealed class AdminEndpoints : IEndpointGroup
    {
        public void Map(IEndpointRouteBuilder builder)
        {
            RouteGroupBuilder group = builder.MapGroup("admin").RequireAuthorization().WithTags(ApiTags.Admin);

            group
                .MapGet("access-requests", GetAccessRequests)
                .WithName(nameof(GetAccessRequests))
                .WithSummary("Listar solicitações de acesso")
                .WithDescription(
                    "Lista as solicitações de acesso com a situação informada no parâmetro status " +
                    "(Pending, Approved ou Rejected), com e-mail, nome e datas de cada uma. " +
                    "Só administradores podem usar este endpoint.")
                .ProducesWithDescription<IReadOnlyList<AccessRequestResponse>>(StatusCodes.Status200OK,
                    "Lista das solicitações com a situação informada. Vem vazia quando não há nenhuma.")
                .ProducesProblemWithDescription(StatusCodes.Status400BadRequest,
                    "Parâmetro status ausente ou com valor que não é Pending, Approved ou Rejected.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status403Forbidden,
                    "O usuário autenticado não é administrador.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");

            group
                .MapPost("access-request/approve", ApproveAccessRequest)
                .WithName(nameof(ApproveAccessRequest))
                .WithSummary("Aprovar uma solicitação de acesso")
                .WithDescription(
                    "Aprova a solicitação de acesso pendente com o ID informado e envia a quem pediu um e-mail " +
                    "com o link para criar a senha. O link gerado na aprovação substitui o enviado no pedido, " +
                    "que deixa de funcionar. Só administradores podem usar este endpoint.")
                .ProducesWithDescription(StatusCodes.Status204NoContent,
                    "Solicitação aprovada. O e-mail com o link para criar a senha é enviado a quem pediu.")
                .ProducesProblemWithDescription(StatusCodes.Status400BadRequest,
                    "Dados inválidos, ou a solicitação já foi aprovada ou recusada antes.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status403Forbidden,
                    "O usuário autenticado não é administrador.")
                .ProducesProblemWithDescription(StatusCodes.Status404NotFound,
                    "Não existe solicitação de acesso com o ID informado.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");
        }

        private static async Task<IResult> GetAccessRequests([AsParameters] GetAccessRequestsRequest request, IMediator mediator, CancellationToken cancellationToken)
        {
            Result<IReadOnlyList<AccessRequestResponse>> result = await mediator.Send(request.ToCommand(), cancellationToken);
            return result.ToHttpResult(onSuccess: TypedResults.Ok);
        }

        private static async Task<IResult> ApproveAccessRequest([FromBody] ApproveAccessRequestRequest request, IMediator mediator, CancellationToken cancellationToken)
        {
            Result result = await mediator.Send(request.ToCommand(), cancellationToken);
            return result.ToHttpResult(onSuccess: TypedResults.NoContent);
        }
    }
}

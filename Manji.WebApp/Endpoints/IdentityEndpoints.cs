using Manji.Application.UseCases.Identity;
using Manji.Application.UseCases.Identity.RequestAccess;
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
    internal sealed class IdentityEndpoints : IEndpointGroup
    {
        public void Map(IEndpointRouteBuilder builder)
        {
            RouteGroupBuilder group = builder.MapGroup("identity").AllowAnonymous().WithTags(ApiTags.Identity);

            group
                .MapPost("access-request", RequestAccess)
                .WithName(nameof(RequestAccess))
                .WithSummary("Solicitar acesso ao Manji")
                .WithDescription(
                    "Registra um pedido de acesso com o e-mail e o nome informados. " +
                    "O pedido fica pendente até ser aprovado ou recusado pelo administrador; " +
                    "enquanto houver um pedido pendente para o mesmo e-mail, um novo pedido é recusado.")
                .ProducesWithDescription<AccessRequestResponse>(StatusCodes.Status201Created,
                    "Solicitação registrada. Ela fica com a situação Pending até a decisão do administrador.")
                .ProducesProblemWithDescription(StatusCodes.Status400BadRequest,
                    "Dados inválidos: e-mail ausente ou mal formatado, ou nome ausente ou longo demais.")
                .ProducesProblemWithDescription(StatusCodes.Status409Conflict,
                    "Já existe uma solicitação pendente para este e-mail.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");
        }

        private static async Task<IResult> RequestAccess([FromBody] RequestAccessRequest request, IMediator mediator, CancellationToken cancellationToken)
        {
            RequestAccessCommand command = request.ToCommand();
            Result<AccessRequestResponse> result = await mediator.Send(command, cancellationToken);

            return result.ToHttpResult(onSuccess: response => TypedResults.Created((string?)null, response));
        }
    }
}

using Manji.Application.Abstractions.Identity;
using Manji.Application.UseCases.Identity;
using Manji.Application.UseCases.Identity.AuthenticateUser;
using Manji.Application.UseCases.Identity.CompleteAccessRequest;
using Manji.Application.UseCases.Identity.GetAuthenticatedUser;
using Manji.Application.UseCases.Identity.GetRequestAccessStatus;
using Manji.Application.UseCases.Identity.RequestAccess;
using Manji.Application.UseCases.Identity.ResetPassword;
using Manji.Domain.Patterns.Results;
using Manji.WebApp.Authentication;
using Manji.WebApp.Endpoints.Abstractions;
using Manji.WebApp.Extensions;
using Manji.WebApp.Hosting.RateLimit;
using Manji.WebApp.Models.Identity;
using Manji.WebApp.OpenApi;
using Manji.WebApp.OpenApi.Extensions;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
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
                .RequireRateLimiting(RateLimitPolicies.Expensive)
                .WithSummary("Solicitar acesso ao Manji")
                .WithDescription(
                    "Registra um pedido de acesso com o e-mail e o nome informados e envia ao e-mail um link de acompanhamento. " +
                    "A resposta é sempre a mesma, exista ou não um pedido para o e-mail, para não revelar quem já pediu acesso. " +
                    "Se já houver um pedido pendente para o e-mail, nenhum pedido novo é criado: um novo link é enviado " +
                    "e o link anterior deixa de funcionar.")
                .ProducesWithDescription(StatusCodes.Status202Accepted,
                    "Pedido recebido. O link de acompanhamento é enviado ao e-mail informado.")
                .ProducesProblemWithDescription(StatusCodes.Status400BadRequest,
                    "Dados inválidos: e-mail ausente ou mal formatado, ou nome ausente ou longo demais.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");

            group
                .MapPost("access-request/status", GetAccessRequestStatus)
                .WithName(nameof(GetAccessRequestStatus))
                .WithSummary("Consultar a situação de uma solicitação de acesso")
                .WithDescription(
                    "Retorna a situação (pendente, aprovada ou recusada) da solicitação ligada ao token enviado por e-mail. " +
                    "O token vai no corpo da requisição, e não na URL, para não ficar gravado em logs. " +
                    "A resposta não traz e-mail nem nome. Não é preciso estar autenticado.")
                .ProducesWithDescription<AccessRequestStatusResponse>(StatusCodes.Status200OK,
                    "Solicitação encontrada.")
                .ProducesProblemWithDescription(StatusCodes.Status400BadRequest,
                    "Token ausente ou com tamanho diferente de 43 caracteres.")
                .ProducesProblemWithDescription(StatusCodes.Status404NotFound,
                    "Token inválido, substituído por um mais recente ou sem solicitação de acesso ligada a ele.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");

            group
                .MapPost("access-request/complete", CompleteAccessRequest)
                .WithName(nameof(CompleteAccessRequest))
                .WithSummary("Concluir uma solicitação de acesso aprovada")
                .WithDescription(
                    "Cria o usuário a partir da solicitação aprovada ligada ao token enviado por e-mail, com a senha informada. " +
                    "O e-mail e o nome do usuário vêm da solicitação. " +
                    "A senha precisa ter ao menos 6 caracteres, com letra maiúscula, letra minúscula, número e símbolo. " +
                    "Não é preciso estar autenticado.")
                .ProducesWithDescription<Guid>(StatusCodes.Status201Created,
                    "Usuário criado. O corpo traz o identificador do novo usuário.")
                .ProducesProblemWithDescription(StatusCodes.Status400BadRequest,
                    "Dados inválidos (token ou senha ausentes ou com tamanho inválido), senha fora das regras " +
                    "ou solicitação ainda não aprovada.")
                .ProducesProblemWithDescription(StatusCodes.Status404NotFound,
                    "Token inválido, substituído por um mais recente ou sem solicitação de acesso ligada a ele.")
                .ProducesProblemWithDescription(StatusCodes.Status409Conflict,
                    "Já existe um usuário com o e-mail da solicitação.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");

            group
                .MapPost("reset-password/request", RequestPasswordReset)
                .WithName(nameof(RequestPasswordReset))
                .RequireRateLimiting(RateLimitPolicies.Expensive)
                .WithSummary("Solicitar a redefinição de senha")
                .WithDescription(
                    "Envia ao e-mail informado um link para criar uma nova senha, se existir uma conta com esse e-mail. " +
                    "A resposta é sempre a mesma, exista ou não a conta, para não revelar quem tem cadastro no Manji. " +
                    "O link só pode ser usado uma vez e deixa de valer quando a senha é trocada. " +
                    "Não é preciso estar autenticado. Este endpoint aceita 5 tentativas seguidas e depois 1 por minuto.")
                .ProducesWithDescription(StatusCodes.Status204NoContent,
                    "Pedido recebido. Se houver uma conta com o e-mail, o link de redefinição é enviado a ele.")
                .ProducesProblemWithDescription(StatusCodes.Status400BadRequest,
                    "Dados inválidos: e-mail ausente, mal formatado ou longo demais.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");

            group
                .MapPost("reset-password", ResetPassword)
                .WithName(nameof(ResetPassword))
                .RequireRateLimiting(RateLimitPolicies.Expensive)
                .WithSummary("Redefinir a senha")
                .WithDescription(
                    "Troca a senha da conta usando o e-mail e o token do link enviado por POST /identity/reset-password/request. " +
                    "O token vale por 1 hora e só pode ser usado uma vez: depois da troca, ele e os outros links pendentes deixam de valer. " +
                    "A nova senha precisa ter ao menos 6 caracteres, com letra maiúscula, letra minúscula, número e símbolo. " +
                    "A troca também desbloqueia a conta, se ela estava bloqueada por excesso de tentativas de login. " +
                    "Não é preciso estar autenticado. Este endpoint aceita 5 tentativas seguidas e depois 1 por minuto.")
                .ProducesWithDescription(StatusCodes.Status204NoContent,
                    "Senha trocada. O usuário já pode entrar com a nova senha.")
                .ProducesProblemWithDescription(StatusCodes.Status400BadRequest,
                    "Dados inválidos, senha fora das regras, ou link inválido, expirado ou já usado " +
                    "(type User.InvalidPasswordResetToken). Por segurança, e-mail sem conta recebe a mesma resposta de link inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");

            group
                .MapPost("login", AuthenticateUser)
                .WithName(nameof(AuthenticateUser))
                .RequireRateLimiting(RateLimitPolicies.Expensive)
                .WithSummary("Entrar no Manji")
                .WithDescription(
                    "Confere o e-mail e a senha e, se estiverem corretos, grava o token de acesso no cookie " +
                    "__Host-manji_access (HttpOnly, Secure, SameSite=Strict), que o navegador envia sozinho nas próximas requisições. " +
                    "O token não vai no corpo da resposta e não fica acessível ao JavaScript da página. " +
                    "Fora do navegador, o token também é aceito no cabeçalho Authorization, no formato \"Bearer <token>\". " +
                    "Por segurança, e-mail inexistente, senha errada e conta bloqueada recebem a mesma resposta. " +
                    "Depois de 5 senhas erradas seguidas, a conta fica bloqueada por 15 minutos. " +
                    "Este endpoint aceita 5 tentativas seguidas e depois 1 por minuto.")
                .ProducesWithDescription(StatusCodes.Status204NoContent,
                    "Login feito. A resposta traz o cabeçalho Set-Cookie com o token de acesso.")
                .ProducesProblemWithDescription(StatusCodes.Status400BadRequest,
                    "Dados inválidos: e-mail ausente ou mal formatado, ou senha ausente.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "E-mail ou senha inválidos, ou conta bloqueada temporariamente por excesso de tentativas.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");

            group
                .MapPost("logout", SignOutUser)
                .WithName(nameof(SignOutUser))
                .RequireAuthorization()
                .WithSummary("Sair do Manji")
                .WithDescription(
                    "Apaga o cookie com o token de acesso, encerrando a sessão neste navegador. " +
                    "É preciso estar autenticado.")
                .ProducesWithDescription(StatusCodes.Status204NoContent,
                    "Sessão encerrada. A resposta traz o cabeçalho Set-Cookie que apaga o cookie do token.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");

            group
                .MapGet("me", GetAuthenticatedUser)
                .WithName(nameof(GetAuthenticatedUser))
                .RequireAuthorization()
                .WithSummary("Consultar o usuário autenticado")
                .WithDescription(
                    "Retorna os dados do usuário dono da sessão atual: nome, e-mail, papel e data de criação da conta. " +
                    "Os dados vêm do banco, e não do token, então refletem mudanças feitas depois do login. " +
                    "Serve também para o front saber se existe uma sessão aberta. É preciso estar autenticado.")
                .ProducesWithDescription<UserResponse>(StatusCodes.Status200OK,
                    "Sessão válida. O corpo traz os dados do usuário.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status404NotFound,
                    "O token é válido, mas o usuário dele não existe mais.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");
        }

        private static async Task<IResult> RequestAccess([FromBody] RequestAccessRequest request, IMediator mediator, CancellationToken cancellationToken)
        {
            RequestAccessCommand command = request.ToCommand();
            Result result = await mediator.Send(command, cancellationToken);

            return result.ToHttpResult(onSuccess: () => TypedResults.Accepted((string?)null));
        }

        private static async Task<IResult> GetAccessRequestStatus([FromBody] AccessRequestStatusRequest request, IMediator mediator, CancellationToken cancellationToken)
        {
            GetRequestAccessStatusQuery query = request.ToQuery();
            Result<AccessRequestStatusResponse> result = await mediator.Send(query, cancellationToken);

            return result.ToHttpResult(onSuccess: TypedResults.Ok);
        }

        private static async Task<IResult> CompleteAccessRequest([FromBody] CompleteAccessRequestRequest request, IMediator mediator, CancellationToken cancellationToken)
        {
            CompleteAccessRequestCommand command = request.ToCommand();
            Result<Guid> result = await mediator.Send(command, cancellationToken);

            return result.ToHttpResult(onSuccess: userId => TypedResults.Created((string?)null, userId));
        }

        private static async Task<IResult> AuthenticateUser([FromBody] AuthenticateUserRequest request, HttpContext context, IMediator mediator, CancellationToken cancellationToken)
        {
            AuthenticateUserCommand command = request.ToCommand();
            Result<AuthToken> result = await mediator.Send(command, cancellationToken);

            return result.ToHttpResult(onSuccess: token =>
            {
                AuthCookie.Write(context.Response, token);
                return TypedResults.NoContent();
            });
        }

        private static NoContent SignOutUser(HttpContext context)
        {
            AuthCookie.Delete(context.Response);
            return TypedResults.NoContent();
        }

        private static async Task<IResult> GetAuthenticatedUser(IMediator mediator, CancellationToken cancellationToken)
        {
            Result<UserResponse> result = await mediator.Send(new GetAuthenticatedUserCommand(), cancellationToken);
            return result.ToHttpResult(TypedResults.Ok);
        }

        private static async Task<IResult> ResetPassword([FromBody] ResetPasswordRequest request, IMediator mediator, CancellationToken cancellationToken)
        {
            Result result = await mediator.Send(request.ToCommand(), cancellationToken);
            return result.ToHttpResult(onSuccess: () => TypedResults.NoContent());
        }

        private static async Task<NoContent> RequestPasswordReset([FromBody] RequestPasswordResetRequest request, IMediator mediator, CancellationToken cancellationToken)
        {
            await mediator.Send(request.ToCommand(), cancellationToken);
            return TypedResults.NoContent();
        }
    }
}

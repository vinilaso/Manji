using Manji.Application.UseCases.Music.DailyTracks;
using Manji.Application.UseCases.Music.DailyTracks.GenerateDailyTrack;
using Manji.Application.UseCases.Music.DailyTracks.GetCurrentDailyTrack;
using Manji.Domain.Patterns.Results;
using Manji.WebApp.Endpoints.Abstractions;
using Manji.WebApp.Extensions;
using Manji.WebApp.Hosting.RateLimit;
using Manji.WebApp.OpenApi;
using Manji.WebApp.OpenApi.Extensions;
using MediatR;

namespace Manji.WebApp.Endpoints
{
    internal sealed class DailyTrackEndpoints : IEndpointGroup
    {
        private const string BadGatewayDescription =
            "A IA ou o Deezer falharam, ou nenhuma sugestão foi encontrada no Deezer com prévia.";

        public void Map(IEndpointRouteBuilder builder)
        {
            RouteGroupBuilder group = builder.MapGroup("music/daily-track")
                .RequireAuthorization()
                .WithTags(ApiTags.Music);

            group
                .MapGet(string.Empty, GetDailyTrack)
                .WithName(nameof(GetDailyTrack))
                .WithSummary("Consultar a música do dia")
                .WithDescription(
                    "Retorna a música recomendada hoje para o usuário autenticado, com a URL da prévia de 30 segundos do Deezer. " +
                    "O dia segue o fuso de São Paulo e vira à meia-noite.")
                .ProducesWithDescription<DailyTrackResponse>(StatusCodes.Status200OK,
                    "Música do dia.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status404NotFound,
                    "Ainda não há música do dia para o usuário hoje.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");

            group
                .MapPost(string.Empty, GenerateDailyTrack)
                .WithName(nameof(GenerateDailyTrack))
                .WithSummary("Gerar a música do dia")
                .WithDescription(
                    "Gera a música do dia do usuário autenticado. A IA sugere músicas a partir dos artistas e gêneros favoritos, " +
                    "sem repetir as últimas 30 recomendações nem músicas dos artistas favoritos, e a primeira encontrada no Deezer " +
                    "com prévia de 30 segundos é salva. Se a música de hoje já existir, ela é devolvida sem gerar outra. Não tem corpo.")
                .ProducesWithDescription<DailyTrackResponse>(StatusCodes.Status200OK,
                    "Música do dia gerada agora ou já existente.")
                .ProducesProblemWithDescription(StatusCodes.Status400BadRequest,
                    "O usuário não tem artistas nem gêneros favoritos.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.")
                .ProducesProblemWithDescription(StatusCodes.Status502BadGateway, BadGatewayDescription);

            group
                .MapPost("replace", ReplaceDailyTrack)
                .WithName(nameof(ReplaceDailyTrack))
                .RequireRateLimiting(RateLimitPolicies.Expensive)
                .WithSummary("Sugerir outra música do dia")
                .WithDescription(
                    "Escolhe uma nova música do dia para o usuário autenticado, substituindo a de hoje. " +
                    "A música substituída não é sugerida de novo. Não tem corpo. " +
                    "Este endpoint aceita 5 tentativas seguidas e depois 1 por minuto.")
                .ProducesWithDescription<DailyTrackResponse>(StatusCodes.Status200OK,
                    "Nova música do dia.")
                .ProducesProblemWithDescription(StatusCodes.Status400BadRequest,
                    "O usuário não tem artistas nem gêneros favoritos.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.")
                .ProducesProblemWithDescription(StatusCodes.Status502BadGateway, BadGatewayDescription);
        }

        private static async Task<IResult> GetDailyTrack(IMediator mediator, CancellationToken cancellationToken)
        {
            Result<DailyTrackResponse> result = await mediator.Send(new GetCurrentDailyTrackQuery(), cancellationToken);
            return result.ToHttpResult(onSuccess: TypedResults.Ok);
        }

        private static async Task<IResult> GenerateDailyTrack(IMediator mediator, CancellationToken cancellationToken)
        {
            Result<DailyTrackResponse> result = await mediator.Send(new GenerateDailyTrackCommand(), cancellationToken);
            return result.ToHttpResult(onSuccess: TypedResults.Ok);
        }

        private static async Task<IResult> ReplaceDailyTrack(IMediator mediator, CancellationToken cancellationToken)
        {
            Result<DailyTrackResponse> result = await mediator.Send(new GenerateDailyTrackCommand(ReplaceCurrent: true), cancellationToken);
            return result.ToHttpResult(onSuccess: TypedResults.Ok);
        }
    }
}

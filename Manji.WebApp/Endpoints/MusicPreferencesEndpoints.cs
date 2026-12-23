using Manji.Application.UseCases.Music;
using Manji.Application.UseCases.Music.GetMusicPreferences;
using Manji.Domain.Entities.Music;
using Manji.Domain.Patterns.Results;
using Manji.WebApp.Endpoints.Abstractions;
using Manji.WebApp.Extensions;
using Manji.WebApp.Models.Music;
using Manji.WebApp.OpenApi;
using Manji.WebApp.OpenApi.Extensions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Manji.WebApp.Endpoints
{
    internal sealed class MusicPreferencesEndpoints : IEndpointGroup
    {
        public void Map(IEndpointRouteBuilder builder)
        {
            RouteGroupBuilder group = builder.MapGroup("me/music-preferences")
                .RequireAuthorization()
                .WithTags(ApiTags.Music);

            group
                .MapGet(string.Empty, GetMusicPreferences)
                .WithName(nameof(GetMusicPreferences))
                .WithSummary("Consultar as preferências musicais")
                .WithDescription(
                    "Retorna os artistas e gêneros favoritos do usuário autenticado, na ordem em que foram adicionados. " +
                    "Quem nunca salvou preferências recebe as duas listas vazias.")
                .ProducesWithDescription<MusicPreferencesResponse>(StatusCodes.Status200OK,
                    "Preferências do usuário. As listas vêm vazias quando nada foi salvo.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");

            group
                .MapPut(string.Empty, UpdateMusicPreferences)
                .WithName(nameof(UpdateMusicPreferences))
                .WithSummary("Atualizar as preferências musicais")
                .WithDescription(
                    "Substitui os artistas e gêneros favoritos do usuário autenticado pelas listas enviadas. " +
                    "Itens com ID externo vêm do catálogo; itens sem ID externo são cadastrados à mão e " +
                    "reaproveitados se já existirem com o mesmo nome. " +
                    $"São no máximo {MusicPreferences.MaxArtists} artistas e {MusicPreferences.MaxGenres} gêneros.")
                .ProducesWithDescription<MusicPreferencesResponse>(StatusCodes.Status200OK,
                    "Preferências salvas. O corpo traz as listas como ficaram.")
                .ProducesProblemWithDescription(StatusCodes.Status400BadRequest,
                    "Dados inválidos: listas ausentes ou longas demais, nome ou título vazio, ou URL de foto inválida.")
                .ProducesProblemWithDescription(StatusCodes.Status401Unauthorized,
                    "Sem sessão ativa: cookie ausente, token expirado ou inválido.")
                .ProducesProblemWithDescription(StatusCodes.Status429TooManyRequests,
                    "Limite de requisições atingido. Tente novamente após o tempo indicado no cabeçalho Retry-After.");
        }

        private static async Task<IResult> GetMusicPreferences(IMediator mediator, CancellationToken cancellationToken)
        {
            Result<MusicPreferencesResponse> result = await mediator.Send(new GetMusicPreferencesQuery(), cancellationToken);
            return result.ToHttpResult(onSuccess: TypedResults.Ok);
        }

        private static async Task<IResult> UpdateMusicPreferences(
            [FromBody] UpdateMusicPreferencesRequest request,
            IMediator mediator,
            CancellationToken cancellationToken)
        {
            Result<MusicPreferencesResponse> result = await mediator.Send(request.ToCommand(), cancellationToken);
            return result.ToHttpResult(onSuccess: TypedResults.Ok);
        }
    }
}

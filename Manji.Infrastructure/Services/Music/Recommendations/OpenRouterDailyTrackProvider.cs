using Manji.Domain.Abstractions.Music.Recommendations;
using Manji.Domain.Errors.Music;
using Manji.Domain.Patterns.Results;
using Manji.Infrastructure.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Manji.Infrastructure.Services.Music.Recommendations
{
    internal sealed class OpenRouterDailyTrackProvider(
        HttpClient httpClient,
        ILogger<OpenRouterDailyTrackProvider> logger,
        IOptions<OpenRouterSettings> settings,
        TimeProvider timeProvider) : IDailyTrackProvider
    {
        internal static readonly Uri BaseAddress = new("https://openrouter.ai/api/v1/");

        private const string ChatCompletionsPath = "chat/completions";
        private const int MaxLoggedBodyLength = 500;
        private const double Temperature = .9;

        private static readonly TimeSpan RateLimitRetryDelay = TimeSpan.FromSeconds(3);

        private static readonly Error RateLimited = Error.External("OpenRouter.RateLimited", "O limite de requisições do OpenRouter foi atingido.");

        public async Task<Result<IReadOnlyList<DailyTrackSuggestion>>> SuggestTracksAsync(
            IReadOnlyList<string> favoriteArtists,
            IReadOnlyList<string> favoriteGenres,
            IReadOnlyList<DailyTrackSuggestion> recentTracks,
            CancellationToken cancellationToken = default)
        {
            if (favoriteArtists.Count == 0 && favoriteGenres.Count == 0)
                return DailyTrackErrors.MissingPreferences;

            IReadOnlyList<(string Artist, string Title)> recent = [.. recentTracks.Select(track => (track.ArtistName, track.TrackTitle))];

            OpenRouterRequest request = new(
                Models: settings.Value.Models,
                Messages: [new OpenRouterMessage(Role: "user", Content: DailyTrackPrompt.Build(favoriteArtists, favoriteGenres, recent, Random.Shared))],
                Temperature: Temperature
            );

            Result<OpenRouterResponse> response = await SendRequestAsync(request, cancellationToken);

            if (response.IsFailure)
                return response.Error;

            if (response.Value.Choices is not [{ Message.Content: { } content }, ..] || string.IsNullOrWhiteSpace(content))
            {
                logger.LogWarning("OpenRouter returned no content for model {Model}.", response.Value.Model);
                return Error.External("OpenRouter.EmptyResponse", "A IA não devolveu nenhuma sugestão.");
            }

            return ParseSuggestions(content, favoriteArtists, recent);
        }

        private Result<IReadOnlyList<DailyTrackSuggestion>> ParseSuggestions(
            string content,
            IReadOnlyCollection<string> favoriteArtists,
            IReadOnlyCollection<(string Artist, string Title)> recentTracks)
        {
            int start = content.IndexOf('[');
            int end = content.LastIndexOf(']');

            if (start < 0 || end <= start)
                return InvalidContent(content);

            List<SuggestionItem>? items;

            try
            {
                items = JsonSerializer.Deserialize<List<SuggestionItem>>(content.AsSpan(start, end - start + 1));
            }
            catch (JsonException)
            {
                return InvalidContent(content);
            }

            HashSet<string> excludedArtists = new(favoriteArtists.Select(Normalize), StringComparer.Ordinal);
            HashSet<string> excludedTracks = new(recentTracks.Select(track => CreateTrackKey(track.Artist, track.Title)), StringComparer.Ordinal);
            HashSet<string> usedArtists = new(StringComparer.Ordinal);

            List<DailyTrackSuggestion> suggestions = [];

            foreach (SuggestionItem item in items ?? [])
            {
                if (string.IsNullOrWhiteSpace(item.Artist) || string.IsNullOrWhiteSpace(item.Title))
                    continue;

                string artistKey = Normalize(item.Artist);

                if (excludedArtists.Contains(artistKey) || excludedTracks.Contains(CreateTrackKey(item.Artist, item.Title)))
                    continue;

                if (usedArtists.Add(artistKey))
                    suggestions.Add(new DailyTrackSuggestion(TrackTitle: item.Title.Trim(), ArtistName: item.Artist.Trim()));
            }

            if (suggestions.Count == 0)
            {
                logger.LogWarning("OpenRouter suggestions were all invalid or repeated. Content: {Content}", Truncate(content));
                return Error.External("OpenRouter.NoValidSuggestions", "A IA não sugeriu nenhuma música nova.");
            }

            DailyTrackSuggestion[] shuffled = [.. suggestions];
            Random.Shared.Shuffle(shuffled);

            return Result.Success<IReadOnlyList<DailyTrackSuggestion>>(shuffled);
        }

        private async Task<Result<OpenRouterResponse>> SendRequestAsync(OpenRouterRequest request, CancellationToken cancellationToken)
        {
            Result<OpenRouterResponse> response = await SendOnceAsync(request, cancellationToken);

            if (response.IsSuccess || response.Error != RateLimited)
                return response;

            logger.LogWarning("OpenRouter is rate limited. Retrying once in {Delay}.", RateLimitRetryDelay);
            await Task.Delay(RateLimitRetryDelay, timeProvider, cancellationToken);

            return await SendOnceAsync(request, cancellationToken);
        }

        private async Task<Result<OpenRouterResponse>> SendOnceAsync(OpenRouterRequest request, CancellationToken cancellationToken)
        {
            try
            {
                using HttpRequestMessage requestMessage = new(HttpMethod.Post, ChatCompletionsPath)
                {
                    Content = JsonContent.Create(request)
                };

                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", settings.Value.ApiKey);

                using HttpResponseMessage responseMessage = await httpClient.SendAsync(requestMessage, cancellationToken);

                if (!responseMessage.IsSuccessStatusCode)
                {
                    string body = await responseMessage.Content.ReadAsStringAsync(cancellationToken);

                    if (responseMessage.StatusCode == HttpStatusCode.TooManyRequests)
                        logger.LogWarning("OpenRouter returned HTTP 429: {Body}", Truncate(body));
                    else
                        logger.LogError("OpenRouter returned HTTP {StatusCode}: {Body}", (int)responseMessage.StatusCode, Truncate(body));

                    return ToHttpError(responseMessage.StatusCode);
                }

                OpenRouterResponse? response = await responseMessage.Content.ReadFromJsonAsync<OpenRouterResponse>(cancellationToken);

                if (response is null)
                    return Error.External("OpenRouter.EmptyResponse", "A resposta da API do OpenRouter veio vazia.");

                return response;
            }
            catch (HttpRequestException e)
            {
                logger.LogError(e, "Failed to reach the OpenRouter API.");
                return Error.External("OpenRouter.NetworkError", "Falha de rede ao tentar contatar a API do OpenRouter.");
            }
            catch (TaskCanceledException e) when (!cancellationToken.IsCancellationRequested)
            {
                logger.LogError(e, "The OpenRouter API timed out.");
                return Error.External("OpenRouter.Timeout", "A API do OpenRouter demorou demais para responder.");
            }
            catch (JsonException e)
            {
                logger.LogError(e, "Failed to deserialize the OpenRouter response.");
                return Error.External("OpenRouter.InvalidResponse", "A resposta da API do OpenRouter não é um JSON válido.");
            }
        }

        private Error InvalidContent(string content)
        {
            logger.LogWarning("OpenRouter content is not the expected JSON array: {Content}", Truncate(content));
            return Error.External("OpenRouter.InvalidSuggestions", "A IA respondeu fora do formato esperado.");
        }

        private static Error ToHttpError(HttpStatusCode statusCode) => statusCode switch
        {
            HttpStatusCode.Unauthorized => Error.External("OpenRouter.Unauthorized", "A chave da API do OpenRouter é inválida."),
            HttpStatusCode.PaymentRequired => Error.External("OpenRouter.InsufficientCredits", "A conta do OpenRouter está sem créditos."),
            HttpStatusCode.TooManyRequests => RateLimited,
            _ => Error.External("OpenRouter.Unavailable", "A API do OpenRouter está indisponível.")
        };

        private static string CreateTrackKey(string artist, string title) => $"{Normalize(artist)}|{Normalize(title)}";

        private static string Normalize(string value) => value.Trim().ToUpperInvariant();

        private static string Truncate(string value) =>
            value.Length <= MaxLoggedBodyLength ? value : value[..MaxLoggedBodyLength];

        private sealed record SuggestionItem(
            [property: JsonPropertyName("artist")] string? Artist,
            [property: JsonPropertyName("title")] string? Title
        );

        private sealed record OpenRouterRequest(
            [property: JsonPropertyName("models")] IReadOnlyList<string> Models,
            [property: JsonPropertyName("messages")] IReadOnlyList<OpenRouterMessage> Messages,
            [property: JsonPropertyName("temperature")] double Temperature
        );

        private sealed record OpenRouterMessage(
            [property: JsonPropertyName("role")] string Role,
            [property: JsonPropertyName("content")] string? Content
        );

        private sealed record OpenRouterResponse(
            [property: JsonPropertyName("model")] string? Model,
            [property: JsonPropertyName("choices")] IReadOnlyList<OpenRouterChoice>? Choices
        );

        private sealed record OpenRouterChoice(
            [property: JsonPropertyName("message")] OpenRouterMessage Message
        );
    }
}

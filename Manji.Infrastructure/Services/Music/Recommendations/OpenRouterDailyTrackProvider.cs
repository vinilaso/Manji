using Manji.Domain.Abstractions.Music.Recommendations;
using Manji.Domain.Errors.Music;
using Manji.Domain.Patterns.Results;
using Manji.Infrastructure.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Manji.Infrastructure.Services.Music.Recommendations
{
    internal sealed class OpenRouterDailyTrackProvider(
        HttpClient httpClient,
        ILogger<OpenRouterDailyTrackProvider> logger,
        IOptions<OpenRouterSettings> settings) : IDailyTrackProvider
    {
        internal static readonly Uri BaseAddress = new("https://openrouter.ai/api/v1/");

        private const string ChatCompletionsPath = "chat/completions";
        private const int MaxLoggedBodyLength = 500;
        private const double Temperature = .9;

        private static readonly Error RateLimited = Error.External("OpenRouter.RateLimited", "O limite de requisições do OpenRouter foi atingido.");
        private static readonly Error Unauthorized = Error.External("OpenRouter.Unauthorized", "A chave da API do OpenRouter é inválida.");
        private static readonly Error InsufficientCredits = Error.External("OpenRouter.InsufficientCredits", "A conta do OpenRouter está sem créditos.");

        public async Task<Result<IReadOnlyList<DailyTrackSuggestion>>> SuggestTracksAsync(
            IReadOnlyList<string> favoriteArtists,
            IReadOnlyList<string> favoriteGenres,
            IReadOnlyList<DailyTrackSuggestion> recentTracks,
            CancellationToken cancellationToken = default)
        {
            if (favoriteArtists.Count == 0 && favoriteGenres.Count == 0)
                return DailyTrackErrors.MissingPreferences;

            IReadOnlyList<(string Artist, string Title)> recent = [.. recentTracks.Select(track => (track.ArtistName, track.TrackTitle))];
            IReadOnlyList<OpenRouterMessage> messages =
            [
                new OpenRouterMessage(Role: "system", Content: DailyTrackPrompt.SystemMessage),
                new OpenRouterMessage(Role: "user", Content: DailyTrackPrompt.Build(favoriteArtists, favoriteGenres, recent, Random.Shared))
            ];

            Error lastError = Error.External("OpenRouter.NoModels", "Nenhum modelo do OpenRouter está configurado.");

            foreach (string model in settings.Value.Models)
            {
                Result<IReadOnlyList<DailyTrackSuggestion>> suggestions = await SuggestWithModelAsync(model, messages, favoriteArtists, recent, cancellationToken);

                if (suggestions.IsSuccess)
                    return suggestions;

                lastError = suggestions.Error;

                if (IsFatal(lastError))
                    return lastError;

                logger.LogWarning("OpenRouter model {Model} failed with {Code}. Trying the next model.", model, lastError.Code);
            }

            return lastError;
        }

        private async Task<Result<IReadOnlyList<DailyTrackSuggestion>>> SuggestWithModelAsync(
            string model,
            IReadOnlyList<OpenRouterMessage> messages,
            IReadOnlyCollection<string> favoriteArtists,
            IReadOnlyCollection<(string Artist, string Title)> recentTracks,
            CancellationToken cancellationToken)
        {
            OpenRouterRequest request = new(Model: model, Messages: messages, Temperature: Temperature);

            Result<OpenRouterResponse> response = await SendOnceAsync(request, cancellationToken);

            if (response.IsFailure)
                return response.Error;

            if (response.Value.Choices is not [{ Message.Content: { } content }, ..] || string.IsNullOrWhiteSpace(content))
            {
                logger.LogWarning("OpenRouter returned no content for model {Model}.", model);
                return Error.External("OpenRouter.EmptyResponse", "A IA não devolveu nenhuma sugestão.");
            }

            return ParseSuggestions(content, favoriteArtists, recentTracks);
        }

        /// <summary>
        /// Erros que não melhoram trocando de modelo: a chave ou a conta têm problema.
        /// </summary>
        private static bool IsFatal(Error error)
        {
            return error == Unauthorized || error == InsufficientCredits;
        }

        private Result<IReadOnlyList<DailyTrackSuggestion>> ParseSuggestions(
            string content,
            IReadOnlyCollection<string> favoriteArtists,
            IReadOnlyCollection<(string Artist, string Title)> recentTracks)
        {
            if (ExtractLastSuggestionArray(content) is not List<SuggestionItem> items)
                return InvalidContent(content);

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
                        logger.LogWarning("OpenRouter returned HTTP 429 for model {Model}: {Body}", request.Model, Truncate(body));
                    else
                        logger.LogWarning("OpenRouter returned HTTP {StatusCode} for model {Model}: {Body}", (int)responseMessage.StatusCode, request.Model, Truncate(body));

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

        /// <summary>
        /// Procura no texto da IA os arrays JSON de sugestões e devolve o último válido.
        /// Alguns modelos cercam o JSON com texto ou blocos de código, ou mandam uma lista corrigida depois da primeira.
        /// </summary>
        private static List<SuggestionItem>? ExtractLastSuggestionArray(string content)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(content);
            List<SuggestionItem>? last = null;

            for (int index = Array.IndexOf(bytes, (byte)'['); index >= 0; index = Array.IndexOf(bytes, (byte)'[', index + 1))
            {
                Utf8JsonReader reader = new(bytes.AsSpan(index), new JsonReaderOptions
                {
                    AllowTrailingCommas = true,
                    CommentHandling = JsonCommentHandling.Skip
                });

                try
                {
                    if (JsonSerializer.Deserialize<List<SuggestionItem>>(ref reader) is { Count: > 0 } items
                        && items.Any(item => !string.IsNullOrWhiteSpace(item.Artist) && !string.IsNullOrWhiteSpace(item.Title)))
                    {
                        last = items;
                        index += (int)reader.BytesConsumed - 1;
                    }
                }
                catch (JsonException)
                {
                    // Não é um array de sugestões a partir deste '['; tenta o próximo.
                }
            }

            return last;
        }

        private Error InvalidContent(string content)
        {
            logger.LogWarning("OpenRouter content is not the expected JSON array: {Content}", Truncate(content));
            return Error.External("OpenRouter.InvalidSuggestions", "A IA respondeu fora do formato esperado.");
        }

        private static Error ToHttpError(HttpStatusCode statusCode) => statusCode switch
        {
            HttpStatusCode.Unauthorized => Unauthorized,
            HttpStatusCode.PaymentRequired => InsufficientCredits,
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
            [property: JsonPropertyName("model")] string Model,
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

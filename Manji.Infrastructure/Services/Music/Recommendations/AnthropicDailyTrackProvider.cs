using Manji.Domain.Abstractions.Music.Recommendations;
using Manji.Domain.Errors.Music;
using Manji.Domain.Patterns.Results;
using Manji.Infrastructure.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Manji.Infrastructure.Services.Music.Recommendations
{
    internal sealed class AnthropicDailyTrackProvider(
        HttpClient httpClient,
        IOptions<AnthropicSettings> settings,
        ILogger<AnthropicDailyTrackProvider> logger) : IDailyTrackProvider
    {
        internal static readonly Uri BaseAddress = new("https://api.anthropic.com/");

        private const string MessagesPath = "v1/messages";
        private const string Effort = "low";
        private const int MaxLoggedBodyLength = 500;

        private static readonly JsonElement SuggestionsSchema = JsonDocument.Parse("""
            {
              "type": "object",
              "properties": {
                "suggestions": {
                  "type": "array",
                  "items": {
                    "type": "object",
                    "properties": {
                      "artist": { "type": "string" },
                      "title": { "type": "string" }
                    },
                    "required": ["artist", "title"],
                    "additionalProperties": false
                  }
                }
              },
              "required": ["suggestions"],
              "additionalProperties": false
            }
            """).RootElement.Clone();

        public async Task<Result<IReadOnlyList<DailyTrackSuggestion>>> SuggestTracksAsync(
            IReadOnlyList<string> favoriteArtists,
            IReadOnlyList<string> favoriteGenres,
            IReadOnlyList<DailyTrackSuggestion> recentTracks,
            CancellationToken cancellationToken = default)
        {
            if (favoriteArtists.Count == 0 && favoriteGenres.Count == 0)
                return DailyTrackErrors.MissingPreferences;

            IReadOnlyList<(string Artist, string Title)> recent = [.. recentTracks.Select(track => (track.ArtistName, track.TrackTitle))];

            AnthropicRequest request = new(
                Model: settings.Value.Model,
                MaxTokens: settings.Value.MaxTokens,
                CacheControl: new AnthropicCacheControl("ephemeral"),
                System: DailyTrackPrompt.SystemMessage,
                Messages: [new AnthropicMessage("user", DailyTrackPrompt.Build(favoriteArtists, favoriteGenres, recent, Random.Shared))],
                OutputConfig: new AnthropicOutputConfig(Effort, new AnthropicOutputFormat("json_schema", SuggestionsSchema)));

            Result<AnthropicResponse> response = await SendAsync(request, cancellationToken);

            if (response.IsFailure)
                return response.Error;

            return ReadSuggestions(response.Value, favoriteArtists, recent);
        }

        private Result<IReadOnlyList<DailyTrackSuggestion>> ReadSuggestions(
            AnthropicResponse response,
            IReadOnlyCollection<string> favoriteArtists,
            IReadOnlyCollection<(string Artist, string Title)> recentTracks)
        {
            if (response.Usage is { } usage)
                logger.LogInformation(
                    "Anthropic usage: {InputTokens} input, {OutputTokens} output, {CacheReadTokens} read from cache.",
                    usage.InputTokens, usage.OutputTokens, usage.CacheReadInputTokens ?? 0);

            if (response.StopReason == "max_tokens")
            {
                logger.LogWarning("Anthropic stopped at max_tokens ({MaxTokens}).", settings.Value.MaxTokens);
                return AnthropicErrors.Truncated;
            }

            if (response.StopReason == "refusal")
                return AnthropicErrors.Refused;

            string? text = response.Content?
                .Where(block => block.Type == "text" && !string.IsNullOrWhiteSpace(block.Text))
                .Select(block => block.Text)
                .LastOrDefault();

            if (text is null)
                return AnthropicErrors.EmptyResponse;

            SuggestionPayload? payload;

            try
            {
                payload = JsonSerializer.Deserialize<SuggestionPayload>(text);
            }
            catch (JsonException)
            {
                logger.LogWarning("Anthropic content is not the expected JSON: {Content}", Truncate(text));
                return AnthropicErrors.InvalidSuggestions;
            }

            return FilterSuggestions(payload?.Suggestions ?? [], favoriteArtists, recentTracks);
        }

        private Result<IReadOnlyList<DailyTrackSuggestion>> FilterSuggestions(
            IReadOnlyList<SuggestionItem> items,
            IReadOnlyCollection<string> favoriteArtists,
            IReadOnlyCollection<(string Artist, string Title)> recentTracks)
        {
            HashSet<string> excludedArtists = new(favoriteArtists.Select(Normalize), StringComparer.Ordinal);
            HashSet<string> excludedTracks = new(recentTracks.Select(track => CreateTrackKey(track.Artist, track.Title)), StringComparer.Ordinal);
            HashSet<string> usedArtists = new(StringComparer.Ordinal);

            List<DailyTrackSuggestion> suggestions = [];

            foreach (SuggestionItem item in items)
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
                logger.LogWarning("Anthropic suggestions were all invalid or repeated.");
                return AnthropicErrors.NoValidSuggestions;
            }

            DailyTrackSuggestion[] shuffled = [.. suggestions];
            Random.Shared.Shuffle(shuffled);

            return Result.Success<IReadOnlyList<DailyTrackSuggestion>>(shuffled);
        }

        private async Task<Result<AnthropicResponse>> SendAsync(AnthropicRequest request, CancellationToken cancellationToken)
        {
            try
            {
                using HttpRequestMessage requestMessage = new(HttpMethod.Post, MessagesPath)
                {
                    Content = JsonContent.Create(request)
                };

                requestMessage.Headers.Add("x-api-key", settings.Value.ApiKey);
                requestMessage.Headers.Add("anthropic-version", settings.Value.Version);

                using HttpResponseMessage responseMessage = await httpClient.SendAsync(requestMessage, cancellationToken);

                if (!responseMessage.IsSuccessStatusCode)
                {
                    string body = await responseMessage.Content.ReadAsStringAsync(cancellationToken);
                    logger.LogWarning("Anthropic returned HTTP {StatusCode}: {Body}", (int)responseMessage.StatusCode, Truncate(body));

                    return ToHttpError(responseMessage.StatusCode);
                }

                AnthropicResponse? response = await responseMessage.Content.ReadFromJsonAsync<AnthropicResponse>(cancellationToken);
                return response is null ? AnthropicErrors.EmptyResponse : response;
            }
            catch (HttpRequestException e)
            {
                logger.LogError(e, "Failed to reach the Anthropic API.");
                return AnthropicErrors.NetworkError;
            }
            catch (TaskCanceledException e) when (!cancellationToken.IsCancellationRequested)
            {
                logger.LogError(e, "The Anthropic API timed out.");
                return AnthropicErrors.Timeout;
            }
            catch (JsonException e)
            {
                logger.LogError(e, "Failed to deserialize the Anthropic response.");
                return AnthropicErrors.InvalidResponse;
            }
        }

        private static Error ToHttpError(HttpStatusCode statusCode) => (int)statusCode switch
        {
            401 or 403 => AnthropicErrors.Unauthorized,
            429 => AnthropicErrors.RateLimited,
            529 => AnthropicErrors.Overloaded,
            400 => AnthropicErrors.InvalidRequest,
            _ => AnthropicErrors.Unavailable
        };

        private static string CreateTrackKey(string artist, string title) => $"{Normalize(artist)}|{Normalize(title)}";

        private static string Normalize(string value) => value.Trim().ToUpperInvariant();

        private static string Truncate(string value) =>
            value.Length <= MaxLoggedBodyLength ? value : value[..MaxLoggedBodyLength];

        private sealed record SuggestionPayload(
            [property: JsonPropertyName("suggestions")] IReadOnlyList<SuggestionItem>? Suggestions);

        private sealed record SuggestionItem(
            [property: JsonPropertyName("artist")] string? Artist,
            [property: JsonPropertyName("title")] string? Title);

        private sealed record AnthropicRequest(
            [property: JsonPropertyName("model")] string Model,
            [property: JsonPropertyName("max_tokens")] int MaxTokens,
            [property: JsonPropertyName("cache_control")] AnthropicCacheControl CacheControl,
            [property: JsonPropertyName("system")] string System,
            [property: JsonPropertyName("messages")] IReadOnlyList<AnthropicMessage> Messages,
            [property: JsonPropertyName("output_config")] AnthropicOutputConfig OutputConfig);

        private sealed record AnthropicMessage(
            [property: JsonPropertyName("role")] string Role,
            [property: JsonPropertyName("content")] string Content);

        private sealed record AnthropicCacheControl(
            [property: JsonPropertyName("type")] string Type);

        private sealed record AnthropicOutputConfig(
            [property: JsonPropertyName("effort")] string Effort,
            [property: JsonPropertyName("format")] AnthropicOutputFormat Format);

        private sealed record AnthropicOutputFormat(
            [property: JsonPropertyName("type")] string Type,
            [property: JsonPropertyName("schema")] JsonElement Schema);

        private sealed record AnthropicResponse(
            [property: JsonPropertyName("content")] IReadOnlyList<AnthropicContentBlock>? Content,
            [property: JsonPropertyName("stop_reason")] string? StopReason,
            [property: JsonPropertyName("usage")] AnthropicUsage? Usage);

        private sealed record AnthropicContentBlock(
            [property: JsonPropertyName("type")] string? Type,
            [property: JsonPropertyName("text")] string? Text);

        private sealed record AnthropicUsage(
            [property: JsonPropertyName("input_tokens")] int InputTokens,
            [property: JsonPropertyName("output_tokens")] int OutputTokens,
            [property: JsonPropertyName("cache_read_input_tokens")] int? CacheReadInputTokens);
    }
}
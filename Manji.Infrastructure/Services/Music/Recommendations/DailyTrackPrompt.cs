using System.Text;

namespace Manji.Infrastructure.Services.Music.Recommendations
{
    internal static class DailyTrackPrompt
    {
        internal const int SuggestionCount = 8;

        private const int MaxHistoryItems = 30;
        private const int MaxRecentArtists = 10;
        private const int MaxFocusArtists = 2;
        private const int MaxFocusGenres = 2;
        private const int MaxNameLength = 80;

        /// <summary>
        /// Instruções fixas de papel e formato, enviadas como mensagem de sistema.
        /// </summary>
        internal static readonly string SystemMessage = $$"""
            You are a music curator who recommends songs that exist on Deezer.

            Output format (follow it exactly):
            - Reply with a single JSON array and nothing else.
            - Do not use Markdown, code fences, comments, explanations, notes or corrections.
            - The array has exactly {{SuggestionCount}} objects, each with exactly two string keys: "artist" and "title".
            - "artist" is the main artist only, with the official spelling used on streaming services. Do not list featured artists.
            - "title" is the official song title only. Do not include the artist name, "feat.", "(Remix)", "(Live)", "(Remastered)", album names or years.
            - Each artist appears at most once.
            - If you are not sure a song exists with that exact title, choose a different song.

            Example of a valid reply:
            [{"artist":"Caetano Veloso","title":"Leãozinho"},{"artist":"Björk","title":"Jóga"}]
            """;

        private static readonly string[] Angles =
        [
            "lesser-known artists with a small but devoted following",
            "deep cuts rather than each artist's most popular song",
            "songs released in the last three years",
            "songs from the 2000s or early 2010s",
            "artists from outside the United States and the United Kingdom",
            "songs from debut albums or EPs",
            "collaborations between two artists",
            "underground or independent releases"
        ];

        /// <summary>
        /// Monta o pedido do dia, enviado como mensagem do usuário.
        /// </summary>
        internal static string Build(
            IReadOnlyList<string> artists,
            IReadOnlyList<string> genres,
            IReadOnlyList<(string Artist, string Title)> recentTracks,
            Random random)
        {
            ArgumentNullException.ThrowIfNull(artists);
            ArgumentNullException.ThrowIfNull(genres);
            ArgumentNullException.ThrowIfNull(recentTracks);
            ArgumentNullException.ThrowIfNull(random);

            if (artists.Count == 0 && genres.Count == 0)
                throw new ArgumentException("At least one favorite artist or genre is required.");

            string[] focusArtists = PickRandom(artists, MaxFocusArtists, random);
            string[] focusGenres = PickRandom(genres, MaxFocusGenres, random);
            string angle = Angles[random.Next(Angles.Length)];

            string[] recentArtists = [.. recentTracks
                .Select(track => track.Artist)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Take(MaxRecentArtists)];

            StringBuilder prompt = new();

            prompt.AppendLine(BuildRequest(focusArtists, focusGenres));
            prompt.AppendLine($"Focus today on {angle}.");
            prompt.AppendLine();
            prompt.AppendLine("Rules:");
            prompt.AppendLine("- Only real songs, officially released and available on Deezer.");
            prompt.AppendLine("- Prefer the original studio version of each song.");
            prompt.AppendLine("- Avoid the most obvious picks. Mix well-known and lesser-known artists.");
            prompt.AppendLine("- The songs should suit the taste described above, not just share a genre label.");

            if (artists.Count > 0)
                prompt.AppendLine($"- Do not include songs by the favorite artists themselves: {FormatList(artists)}.");

            if (recentArtists.Length > 0)
                prompt.AppendLine($"- Do not include songs by these recently suggested artists: {FormatList(recentArtists)}.");

            if (recentTracks.Count > 0)
            {
                prompt.AppendLine("- Do not recommend any of these recently suggested songs:");

                foreach ((string artist, string title) in recentTracks.Take(MaxHistoryItems))
                    prompt.AppendLine($"  - {Quote(artist)} - {Quote(title)}");
            }

            prompt.AppendLine();
            prompt.Append($"Reply only with the JSON array of {SuggestionCount} songs.");

            return prompt.ToString();
        }

        private static string BuildRequest(string[] artists, string[] genres) => (artists.Length, genres.Length) switch
        {
            ( > 0, > 0) => $"Recommend {SuggestionCount} songs for someone who loves the artists {FormatList(artists)} and the genres {FormatList(genres)}.",
            ( > 0, _) => $"Recommend {SuggestionCount} songs for someone who loves the artists {FormatList(artists)}.",
            _ => $"Recommend {SuggestionCount} songs for someone who loves the genres {FormatList(genres)}."
        };

        private static string[] PickRandom(IReadOnlyList<string> values, int count, Random random)
        {
            string[] shuffled = [.. values];
            random.Shuffle(shuffled);
            return shuffled[..Math.Min(count, shuffled.Length)];
        }

        private static string FormatList(IEnumerable<string> values) => string.Join(", ", values.Select(Quote));

        private static string Quote(string value)
        {
            string clean = string.Join(' ', value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)).Replace("\"", "'");
            return $"\"{(clean.Length > MaxNameLength ? clean[..MaxNameLength] : clean)}\"";
        }
    }
}

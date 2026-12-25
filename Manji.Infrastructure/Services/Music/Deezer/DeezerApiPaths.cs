using Microsoft.AspNetCore.WebUtilities;
using System.Globalization;

namespace Manji.Infrastructure.Services.Music.Deezer
{
    internal static class DeezerApiPaths
    {
        internal static string SearchTracks(string query, int limit) => Search("track", query, limit);
        internal static string FindTrack(string externalId) => $"track/{Uri.EscapeDataString(externalId)}";

        private static string Search(string type, string query, int limit)
        {
            return QueryHelpers.AddQueryString($"search/{type}", new Dictionary<string, string?>
            {
                ["q"] = query,
                ["limit"] = limit.ToString(CultureInfo.InvariantCulture)
            });
        }
    }
}

namespace Manji.WebApp.Hosting.RateLimit
{
    internal sealed class RateLimitingSettings
    {
        public const string SectionName = "RateLimiting";

        public string? TrustedProxyNetwork { get; init; }
    }
}

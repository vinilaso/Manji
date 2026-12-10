using Microsoft.AspNetCore.RateLimiting;
using System.Globalization;
using System.Net;
using System.Security.Claims;
using System.Threading.RateLimiting;

namespace Manji.WebApp.Hosting.RateLimit
{
    internal static class RateLimitingExtensions
    {
        internal static IServiceCollection AddRateLimiting(this IServiceCollection services)
        {
            services.AddOptions<RateLimitingSettings>()
                .BindConfiguration(RateLimitingSettings.SectionName)
                .Validate(
                    settings => string.IsNullOrWhiteSpace(settings.TrustedProxyNetwork) || IPNetwork.TryParse(settings.TrustedProxyNetwork, out _),
                    "RateLimiting:TrustedProxyNetwork must be a valid CIDR (e.g. 172.30.0.0/24).")
                .ValidateOnStart();

            services.AddSingleton<ClientIpResolver>();

            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                options.OnRejected = WriteRejectionAsync;

                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                    RateLimitPartition.GetFixedWindowLimiter(GetClientKey(context), _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 120,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0
                    }));

                options.AddPolicy(RateLimitPolicies.Api, context =>
                    RateLimitPartition.GetSlidingWindowLimiter(GetClientKey(context), _ => new SlidingWindowRateLimiterOptions
                    {
                        PermitLimit = 60,
                        Window = TimeSpan.FromMinutes(1),
                        SegmentsPerWindow = 6,
                        QueueLimit = 0
                    }));

                options.AddPolicy(RateLimitPolicies.Expensive, context =>
                    RateLimitPartition.GetTokenBucketLimiter(GetClientKey(context), _ => new TokenBucketRateLimiterOptions
                    {
                        TokenLimit = 5,
                        TokensPerPeriod = 1,
                        ReplenishmentPeriod = TimeSpan.FromMinutes(1),
                        QueueLimit = 0
                    }));
            });

            return services;
        }

        private static string GetClientKey(HttpContext context)
        {
            string? userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!string.IsNullOrEmpty(userId))
                return $"user:{userId}";

            string? clientIp = context.RequestServices.GetRequiredService<ClientIpResolver>().Resolve(context);
            return $"ip:{clientIp ?? "unknown"}";
        }

        private static async ValueTask WriteRejectionAsync(OnRejectedContext context, CancellationToken cancellationToken)
        {
            HttpResponse response = context.HttpContext.Response;

            if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out TimeSpan retryAfter))
                response.Headers.RetryAfter = Math.Ceiling(retryAfter.TotalSeconds).ToString(CultureInfo.InvariantCulture);

            await Results.Problem(
                statusCode: StatusCodes.Status429TooManyRequests,
                title: "Too many requests",
                detail: "Request limit reached. Try again later."
            ).ExecuteAsync(context.HttpContext);
        }
    }
}
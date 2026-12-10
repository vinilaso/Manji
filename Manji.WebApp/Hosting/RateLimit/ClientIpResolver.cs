using System.Net;
using Microsoft.Extensions.Options;

namespace Manji.WebApp.Hosting.RateLimit
{
    internal sealed class ClientIpResolver
    {
        private const string CloudflareClientIpHeader = "CF-Connecting-IP";

        private readonly IPNetwork? trustedProxyNetwork;

        public ClientIpResolver(IOptions<RateLimitingSettings> options)
        {
            string? network = options.Value.TrustedProxyNetwork;
            trustedProxyNetwork = string.IsNullOrWhiteSpace(network) ? null : IPNetwork.Parse(network);
        }

        public string? Resolve(HttpContext context)
        {
            IPAddress? remoteIp = context.Connection.RemoteIpAddress;

            if (remoteIp is not null && IsTrustedProxy(remoteIp) && TryGetCloudflareIp(context, out IPAddress? clientIp))
                return clientIp.ToString();

            return remoteIp?.ToString();
        }

        private bool IsTrustedProxy(IPAddress address)
        {
            if (IPAddress.IsLoopback(address))
                return true;

            if (address.IsIPv4MappedToIPv6)
                address = address.MapToIPv4();

            return trustedProxyNetwork?.Contains(address) ?? false;
        }

        private static bool TryGetCloudflareIp(HttpContext context, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out IPAddress? clientIp)
        {
            string? header = context.Request.Headers[CloudflareClientIpHeader].FirstOrDefault();
            return IPAddress.TryParse(header, out clientIp);
        }
    }
}
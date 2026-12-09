using System.Reflection.PortableExecutable;

namespace Manji.WebApp.Hosting
{
    internal static class SecurityHeadersExtensions
    {
        private const string ContentSecurityPolicyHeader = "Content-Security-Policy-Report-Only";

        private static readonly string ContentSecurityPolicy = string.Join("; ",
            "default-src 'self'",
            "script-src 'self'",
            "style-src 'self' https://fonts.googleapis.com",
            "font-src https://fonts.gstatic.com",
            "img-src 'self' data:",
            "connect-src 'self'",
            "frame-ancestors 'none'",
            "base-uri 'self'",
            "form-action 'self'",
            "object-src 'none'"
        );

        internal static WebApplication UseSecurityHeaders(this WebApplication app)
        {
            app.Use((context, next) =>
            {
                context.Response.OnStarting(() =>
                {
                    IHeaderDictionary headers = context.Response.Headers;

                    headers[ContentSecurityPolicyHeader] = ContentSecurityPolicy;
                    headers.XContentTypeOptions = "nosniff";
                    headers.XFrameOptions = "DENY";
                    headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
                    headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=(), payment=()";
                    headers["Cross-Origin-Opener-Policy"] = "same-origin-allow-popups";

                    return Task.CompletedTask;
                });

                return next(context);
            });

            return app;
        }
    }
}

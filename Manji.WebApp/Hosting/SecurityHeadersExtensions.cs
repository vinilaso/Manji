namespace Manji.WebApp.Hosting;

internal static class SecurityHeadersExtensions
{
    private const string DevelopmentToolsConnectSources = "http://localhost:* ws://localhost:* wss://localhost:*";

    internal static WebApplication UseSecurityHeaders(this WebApplication app)
    {
        string contentSecurityPolicy = BuildContentSecurityPolicy(app.Environment.IsDevelopment());

        app.Use((context, next) =>
        {
            context.Response.OnStarting(() =>
            {
                IHeaderDictionary headers = context.Response.Headers;

                headers.ContentSecurityPolicy = contentSecurityPolicy;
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

    private static string BuildContentSecurityPolicy(bool isDevelopment)
    {
        string connectSources = isDevelopment
            ? $"'self' {DevelopmentToolsConnectSources}"
            : "'self'";

        return string.Join("; ",
            "default-src 'self'",
            "script-src 'self'",
            "style-src 'self' https://fonts.googleapis.com",
            "font-src https://fonts.gstatic.com",
            "img-src 'self' data:",
            $"connect-src {connectSources}",
            "frame-ancestors 'none'",
            "base-uri 'self'",
            "form-action 'self'",
            "object-src 'none'");
    }
}
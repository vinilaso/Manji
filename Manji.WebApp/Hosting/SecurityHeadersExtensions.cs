﻿namespace Manji.WebApp.Hosting;

internal static class SecurityHeadersExtensions
{
    private const string DevelopmentToolsConnectSources = "http://localhost:* ws://localhost:* wss://localhost:*";
    private const string ApiReferencePath = "/scalar";

    internal static WebApplication UseSecurityHeaders(this WebApplication app)
    {
        bool isDevelopment = app.Environment.IsDevelopment();
        string appPolicy = BuildAppPolicy(isDevelopment);
        string apiReferencePolicy = BuildApiReferencePolicy(isDevelopment);

        app.Use((context, next) =>
        {
            string contentSecurityPolicy = context.Request.Path.StartsWithSegments(ApiReferencePath)
                ? apiReferencePolicy
                : appPolicy;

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

    private const string DeezerApi = "https://api.deezer.com";
    private const string DeezerImages = "https://cdn-images.dzcdn.net https://e-cdns-images.dzcdn.net";
    private const string DeezerPreviews = "https://*.dzcdn.net";

    private static string BuildAppPolicy(bool isDevelopment) => string.Join("; ",
        "default-src 'self'",
        $"script-src 'self' {DeezerApi}",
        "style-src 'self' https://fonts.googleapis.com",
        "font-src https://fonts.gstatic.com",
        $"img-src 'self' data: blob: {DeezerImages}",
        $"media-src 'self' blob: {DeezerPreviews}",
        $"connect-src {ConnectSources(isDevelopment)}",
        "frame-ancestors 'none'",
        "base-uri 'self'",
        "form-action 'self'",
        "object-src 'none'");

    private static string BuildApiReferencePolicy(bool isDevelopment) => string.Join("; ",
        "default-src 'self'",
        "script-src 'self' 'unsafe-inline'",
        "style-src 'self' 'unsafe-inline' https://fonts.googleapis.com",
        "font-src 'self' data: https://fonts.gstatic.com https://fonts.scalar.com",
        "img-src 'self' data: https:",
        $"connect-src {ConnectSources(isDevelopment)}",
        "frame-ancestors 'none'",
        "base-uri 'self'",
        "form-action 'self'",
        "object-src 'none'");

    private static string ConnectSources(bool isDevelopment) => isDevelopment
        ? $"'self' {DevelopmentToolsConnectSources}"
        : "'self'";
}
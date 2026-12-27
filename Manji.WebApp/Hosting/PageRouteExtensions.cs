using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Net.Http.Headers;

namespace Manji.WebApp.Hosting;

internal static class PageRouteExtensions
{
    private const string HtmlContentType = "text/html; charset=utf-8";
    private const string PagesFolder = "pages";
    private const string PageFileName = "index.html";
    private const string RevalidateCacheControl = "no-cache";

    internal static WebApplication UsePublicAssets(this WebApplication app)
    {
        FileExtensionContentTypeProvider contentTypes = new();
        contentTypes.Mappings.Remove(".html");
        contentTypes.Mappings.Remove(".htm");

        app.UseStaticFiles(new StaticFileOptions
        {
            ContentTypeProvider = contentTypes,
            OnPrepareResponse = context =>
                context.Context.Response.Headers[HeaderNames.CacheControl] = RevalidateCacheControl
        });

        return app;
    }

    internal static WebApplication MapPages(this WebApplication app)
    {
        app.MapPage(PageRoutes.Home, "under-construction");
        app.MapPage(PageRoutes.RequestAccess, "request-access");
        app.MapPage(PageRoutes.Access, "access");
        app.MapPage(PageRoutes.Login, "login");
        app.MapPage(PageRoutes.ForgotPassword, "forgot-password");
        app.MapPage(PageRoutes.ResetPassword, "reset-password");
        app.MapPage(PageRoutes.UserHome, "home");
        app.MapPage(PageRoutes.Account, "account");
        app.MapPage(PageRoutes.Preferences, "preferences");
        app.MapPage(PageRoutes.Gallery, "gallery");
        app.MapPage(PageRoutes.Collection, "collection");
        app.MapPage(PageRoutes.MyGroups, "my-groups");
        app.MapPage(PageRoutes.Group, "group");
        app.MapPage(PageRoutes.Admin, "admin-access-requests");

        return app;
    }

    private static void MapPage(this WebApplication app, string route, string pageName)
    {
        string filePath = Path.Combine(app.Environment.WebRootPath, PagesFolder, pageName, PageFileName);

        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Page '{pageName}' was not found.", filePath);

        app.MapGet(route, (HttpContext context) =>
            {
                context.Response.Headers[HeaderNames.CacheControl] = RevalidateCacheControl;
                return TypedResults.PhysicalFile(filePath, HtmlContentType);
            })
           .ExcludeFromDescription();
    }
}

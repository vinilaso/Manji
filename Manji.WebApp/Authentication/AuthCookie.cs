using Manji.Application.Abstractions.Identity;

namespace Manji.WebApp.Authentication
{
    internal static class AuthCookie
    {
        internal const string Name = "__Host-manji_access";

        internal static void Write(HttpResponse response, AuthToken token)
        {
            response.Cookies.Append(Name, token.Value, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Path = "/",
                Expires = token.ExpiresAt,
                IsEssential = true
            });
        }

        internal static void Delete(HttpResponse response)
        {
            response.Cookies.Delete(Name, new CookieOptions
            {
                Path = "/",
                Secure = true,
                SameSite = SameSiteMode.Strict
            });
        }
    }
}

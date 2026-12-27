using Manji.Application.Abstractions.Links;
using Manji.WebApp.Hosting;
using Manji.WebApp.Settings;
using Microsoft.Extensions.Options;

namespace Manji.WebApp.Links
{
    internal sealed class AppLinkGenerator(IOptions<AppSettings> options) : IAppLinkGenerator
    {
        private readonly Uri publicUrl = new(options.Value.PublicUrl, UriKind.Absolute);

        public string AccessRequestPage(string token)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(token);

            UriBuilder link = new(new Uri(publicUrl, PageRoutes.Access))
            {
                Fragment = token
            };

            return link.Uri.AbsoluteUri;
        }

        public string FilePath(Guid id)
        {
            return $"/files/{id}";
        }

        public string GroupPage(Guid id)
        {
            UriBuilder link = new(new Uri(publicUrl, PageRoutes.Group))
            {
                Query = $"id={id}"
            };

            return link.Uri.AbsoluteUri;
        }

        public string ResetPasswordPage(string email, string token)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(email);
            ArgumentException.ThrowIfNullOrWhiteSpace(token);

            UriBuilder link = new(new Uri(publicUrl, PageRoutes.ResetPassword))
            {
                Fragment = $"email={Uri.EscapeDataString(email)}&token={Uri.EscapeDataString(token)}"
            };

            return link.Uri.AbsoluteUri;
        }
    }
}

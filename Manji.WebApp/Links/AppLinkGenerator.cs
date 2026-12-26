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
            return new Uri(publicUrl, $"/files/{id}").AbsoluteUri;
        }

        public string ResetPasswordPage(string token)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(token);

            UriBuilder link = new(new Uri(publicUrl, PageRoutes.ResetPassword))
            {
                Fragment = token
            };

            return link.Uri.AbsoluteUri;
        }
    }
}

using Manji.WebApp.HostedServices.Email;
using Manji.WebApp.Hosting;
using Manji.WebApp.Hosting.RateLimit;
using Manji.WebApp.OpenApi.Extensions;

namespace Manji.WebApp
{
    internal static class DependencyInjection
    {
        internal static IServiceCollection AddWebServices(this IServiceCollection services)
        {
            return services
                .AddErrorHandling()
                .AddRateLimiting()
                .AddApiDocumentation()
                .AddValidation()
                .AddHostedServices();
        }

        private static IServiceCollection AddHostedServices(this IServiceCollection services)
        {
            services.AddHostedService<EmailBackgroundService>();
            return services;
        }
    }
}

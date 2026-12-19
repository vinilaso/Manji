using Manji.Application.Abstractions.Identity;
using Manji.WebApp.Authentication;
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
                .AddHttpContextAccessor()
                .AddAuthentication()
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

        private static IServiceCollection AddAuthentication(this IServiceCollection services)
        {
            services.AddScoped<IUserContext, HttpContextUserContext>();
            return services;
        }
    }
}

using System.Text.Json.Serialization;
using Manji.Application.Abstractions.Identity;
using Manji.Application.Abstractions.Links;
using Manji.WebApp.Authentication;
using Manji.WebApp.HostedServices.Email;
using Manji.WebApp.Hosting;
using Manji.WebApp.Hosting.RateLimit;
using Manji.WebApp.Links;
using Manji.WebApp.OpenApi.Extensions;
using Manji.WebApp.Settings;

namespace Manji.WebApp
{
    internal static class DependencyInjection
    {
        internal static IServiceCollection AddWebServices(this IServiceCollection services)
        {
            return services
                .AddHttpContextAccessor()
                .AddJsonSerialization()
                .AddAppLinks()
                .AddAuthentication()
                .AddErrorHandling()
                .AddRateLimiting()
                .AddApiDocumentation()
                .AddValidation()
                .AddHostedServices();
        }

        private static IServiceCollection AddJsonSerialization(this IServiceCollection services)
        {
            services.ConfigureHttpJsonOptions(options =>
                options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

            return services;
        }

        private static IServiceCollection AddAppLinks(this IServiceCollection services)
        {
            services.AddOptions<AppSettings>()
                .BindConfiguration(AppSettings.SectionName)
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services.AddSingleton<IAppLinkGenerator, AppLinkGenerator>();

            return services;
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

using Manji.Application.Behaviors;
using Manji.Application.Services.Gallery;
using Manji.Application.Services.Music;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Manji.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.TryAddSingleton(TimeProvider.System);
            services.AddScoped<CatalogTrackImporter>();
            services.AddScoped<ICollectionAccess, CollectionAccess>();

            services
                .AddMediatR();

            return services;
        }

        private static IServiceCollection AddMediatR(this IServiceCollection services)
        {
            return services.AddMediatR(configuration =>
            {
                configuration.AddOpenBehavior(typeof(UserAuthorizationBehavior<,>));

                configuration.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
                configuration.LicenseKeyFactory = provider => provider.GetRequiredService<IConfiguration>()["MediatR:LicenseKey"];
            });
        }
    }
}

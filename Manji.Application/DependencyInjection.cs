using Manji.Application.Behaviors;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Manji.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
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

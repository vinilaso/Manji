using Manji.Application.Abstractions.Email;
using Manji.Domain.Abstractions.Database;
using Manji.Domain.Abstractions.Identity.Repositories;
using Manji.Domain.Abstractions.Security;
using Manji.Infrastructure.Database;
using Manji.Infrastructure.Email;
using Manji.Infrastructure.Repositories.Identity;
using Manji.Infrastructure.Services.Security;
using Manji.Infrastructure.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;

namespace Manji.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            return services
                .AddSQLServer(configuration)
                .AddRepositories()
                .AddEmail()
                .AddLocalServices();
        }

        private static IServiceCollection AddSQLServer(this IServiceCollection services, IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("Manji") ?? throw new InvalidOperationException("Connection string is not set.");

            services.AddDbContext<ManjiContext>(
                options => options.UseSqlServer(connectionString, builder => builder.MigrationsAssembly("Manji.Infrastructure"))
            );

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }

        private static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<IAccessRequestRepository, AccessRequestRepository>();
            services.AddScoped<IUserRepository, UserRepository>();

            return services;
        }

        private static IServiceCollection AddEmail(this IServiceCollection services)
        {
            services.AddOptions<EmailSettings>()
                .BindConfiguration(EmailSettings.SectionName)
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services.AddSingleton<IEmailQueue, InMemoryEmailQueue>(services => new InMemoryEmailQueue(500));
            services.AddHttpClient<IEmailService, ResendEmailService>((services, client) =>
            {
                EmailSettings settings = services.GetRequiredService<IOptions<EmailSettings>>().Value;

                client.BaseAddress = new Uri("https://api.resend.com");
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", settings.ApiKey);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("manji-webapp", "1.0"));
            });

            return services;
        }

        private static IServiceCollection AddLocalServices(this IServiceCollection services)
        {
            services.AddSingleton<ISecureTokenGenerator, SHA256SecureTokenGenerator>();
            return services;
        }
    }
}

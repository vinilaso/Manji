using Manji.Domain.Abstractions.Database;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Manji.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            return services
                .AddSQLServer(configuration);
        }

        public static IServiceCollection AddSQLServer(this IServiceCollection services, IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("Manji") ?? throw new InvalidOperationException("Connection string is not set.");

            services.AddDbContext<ManjiContext>(
                options => options.UseSqlServer(connectionString, builder => builder.MigrationsAssembly("Manji.Infrastructure"))
            );

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}

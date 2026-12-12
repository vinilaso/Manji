using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Manji.Infrastructure.Database.Migrations
{
    public static class MigrationManager
    {
        public static IServiceProvider ForceMigration(this IServiceProvider services)
        {
            using IServiceScope scope = services.CreateScope();
            scope.ServiceProvider.GetRequiredService<ManjiContext>().Database.Migrate();

            return services;
        }
    }
}

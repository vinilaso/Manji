using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Manji.Infrastructure.Database
{
    /// <summary>
    /// Creates the context for EF Core tooling (migrations add, migrations bundle) without starting the web host.
    /// The connection string here is only a placeholder: the bundle receives the real one through --connection.
    /// </summary>
    internal sealed class ManjiContextDesignTimeFactory : IDesignTimeDbContextFactory<ManjiContext>
    {
        private const string ConnectionStringVariable = "ConnectionStrings__ManjiMigrator";
        private const string PlaceholderConnectionString = "Server=localhost;Database=MANJI;Trusted_Connection=True;TrustServerCertificate=True";

        public ManjiContext CreateDbContext(string[] args)
        {
            string connectionString = Environment.GetEnvironmentVariable(ConnectionStringVariable) ?? PlaceholderConnectionString;

            DbContextOptions<ManjiContext> options = new DbContextOptionsBuilder<ManjiContext>()
                .UseSqlServer(connectionString, sql => sql.MigrationsAssembly(typeof(ManjiContext).Assembly.GetName().Name))
                .Options;

            return new ManjiContext(options);
        }
    }
}

namespace Manji.WebApp.Hosting
{
    internal static class KestrelHardeningExtensions
    {
        private const long MaxRequestBodyBytes = 1 * 1024 * 1024;

        internal static WebApplicationBuilder HardenKestrel(this WebApplicationBuilder builder)
        {
            builder.WebHost.ConfigureKestrel(options =>
            {
                options.AddServerHeader = false;
                options.Limits.MaxRequestBodySize = MaxRequestBodyBytes;
            });

            return builder;
        }
    }
}

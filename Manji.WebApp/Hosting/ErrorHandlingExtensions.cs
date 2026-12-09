namespace Manji.WebApp.Hosting
{
    internal static class ErrorHandlingExtensions
    {
        internal static IServiceCollection AddErrorHandling(this IServiceCollection services)
        {
            services.AddProblemDetails();
            return services;
        }

        internal static WebApplication UseErrorHandling(this WebApplication app)
        {
            if (!app.Environment.IsDevelopment())
                app.UseExceptionHandler();

            app.UseStatusCodePages();
            return app;
        }
    }
}

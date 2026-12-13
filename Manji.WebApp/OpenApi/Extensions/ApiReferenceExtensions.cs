using Manji.WebApp.OpenApi.Transformers;
using Scalar.AspNetCore;

namespace Manji.WebApp.OpenApi.Extensions
{
    internal static class ApiReferenceExtensions
    {
        internal static IServiceCollection AddApiDocumentation(this IServiceCollection services)
        {
            services.AddOpenApi(options =>
            {
                options.AddDocumentTransformer<ApiDocumentTransformer>();
                options.AddDocumentTransformer<BearerSecuritySchemeDocumentTransformer>();
                options.AddDocumentTransformer<TagDescriptionsDocumentTransformer>();
                options.AddOperationTransformer<BearerSecurityRequirementOperationTransformer>();
            });

            return services;
        }

        internal static WebApplication MapApiReference(this WebApplication app)
        {
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference(options => options.WithTitle("Manji API").AddPreferredSecuritySchemes("Bearer"));
            }

            return app;
        }
    }
}
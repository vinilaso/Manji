using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Manji.WebApp.OpenApi.Transformers
{
    internal sealed class ApiDocumentTransformer : IOpenApiDocumentTransformer
    {
        public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
        {
            document.Info = new OpenApiInfo
            {
                Title = "Manji API",
                Version = "v1"
            };

            return Task.CompletedTask;
        }
    }
}

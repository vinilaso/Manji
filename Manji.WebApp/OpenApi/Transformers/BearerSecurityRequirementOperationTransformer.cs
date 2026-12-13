using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Manji.WebApp.OpenApi.Transformers
{
    internal sealed class BearerSecurityRequirementOperationTransformer : IOpenApiOperationTransformer
    {
        public Task TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken cancellationToken)
        {
            IList<object> metadata = context.Description.ActionDescriptor.EndpointMetadata;

            bool hasAuthorize = metadata.OfType<IAuthorizeData>().Any();
            bool hasAllowAnnonymous = metadata.OfType<IAllowAnonymous>().Any();

            if (hasAuthorize && !hasAllowAnnonymous)
            {
                operation.Security ??= [];
                operation.Security.Add(new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer")] = []
                });
            }

            return Task.CompletedTask;
        }
    }
}

using Manji.WebApp.Endpoints.Abstractions;
using Manji.WebApp.Endpoints.Extensions;
using Manji.WebApp.OpenApi;

namespace Manji.WebApp.Endpoints
{
    internal sealed class HealthEndpoints : IEndpointGroup
    {
        public void Map(IEndpointRouteBuilder builder)
        {
            RouteGroupBuilder group = builder.MapGroup("health")
                .AllowAnonymous()
                .DisableCaching()
                .ExcludeFromDescription()
                .WithTags(ApiTags.Health);

            group.MapGet(string.Empty, TypedResults.Ok);
        }
    }
}

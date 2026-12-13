using Manji.WebApp.Endpoints.Abstractions;
using Manji.WebApp.Endpoints.Extensions;

namespace Manji.WebApp.Endpoints
{
    internal sealed class HealthEndpoints : IEndpointGroup
    {
        public void Map(IEndpointRouteBuilder builder)
        {
            RouteGroupBuilder group = builder.MapGroup("health").AllowAnonymous().DisableCaching().ExcludeFromDescription();

            group.MapGet(string.Empty, TypedResults.Ok);
        }
    }
}

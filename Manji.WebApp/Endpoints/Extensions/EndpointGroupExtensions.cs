using Manji.WebApp.Endpoints.Abstractions;

namespace Manji.WebApp.Endpoints.Extensions
{
    internal static class EndpointGroupExtensions
    {
        internal static IEndpointRouteBuilder MapEndpointGroups(this IEndpointRouteBuilder builder)
        {
            typeof(EndpointGroupExtensions).Assembly.GetTypes()
                .Where(type => type is { IsClass: true, IsAbstract: false } && type.IsAssignableTo(typeof(IEndpointGroup)))
                .Select(Activator.CreateInstance)
                .Cast<IEndpointGroup>()
                .ToList()
                .ForEach(group => group.Map(builder));

            return builder;
        }

        internal static RouteGroupBuilder DisableCaching(this RouteGroupBuilder group)
        {
            group.AddEndpointFilter(async (context, next) =>
            {
                context.HttpContext.Response.Headers.CacheControl = "no-store";
                return await next(context);
            });

            return group;
        }
    }
}

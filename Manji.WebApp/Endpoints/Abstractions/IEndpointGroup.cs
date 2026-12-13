namespace Manji.WebApp.Endpoints.Abstractions
{
    internal interface IEndpointGroup
    {
        void Map(IEndpointRouteBuilder builder);
    }
}

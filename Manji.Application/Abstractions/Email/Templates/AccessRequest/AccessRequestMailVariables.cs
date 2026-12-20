using System.Text.Json.Serialization;

namespace Manji.Application.Abstractions.Email.Templates.AccessRequest
{
    public sealed record AccessRequestMailVariables(
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("link")] string Link
    );
}

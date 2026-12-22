using System.Text.Json.Serialization;

namespace Manji.Application.Abstractions.Email.Templates.AccessRequestApproved
{
    public sealed record AccessRequestApprovedMailVariables(
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("link")] string Link
    );
}

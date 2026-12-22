using System.Text.Json.Serialization;

namespace Manji.Application.Abstractions.Email.Templates.ResetPassword
{
    public sealed record ResetPasswordMailVariables(
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("link")] string Link
    );
}

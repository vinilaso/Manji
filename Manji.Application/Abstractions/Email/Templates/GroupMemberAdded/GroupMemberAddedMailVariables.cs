using System.Text.Json.Serialization;

namespace Manji.Application.Abstractions.Email.Templates.GroupMemberAdded
{
    internal sealed record GroupMemberAddedMailVariables(
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("added_by")] string AddedBy,
        [property: JsonPropertyName("group_name")] string GroupName,
        [property: JsonPropertyName("link")] string Link
    );
}

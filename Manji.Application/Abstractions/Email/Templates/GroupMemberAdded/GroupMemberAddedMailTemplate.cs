namespace Manji.Application.Abstractions.Email.Templates.GroupMemberAdded
{
    public sealed class GroupMemberAddedMailTemplate : IMailTemplate<GroupMemberAddedMailVariables>
    {
        public static readonly GroupMemberAddedMailTemplate Instance = new();

        public string ID => "manji-group-member-added";

        private GroupMemberAddedMailTemplate()
        {
        }
    }
}

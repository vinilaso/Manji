namespace Manji.Application.Abstractions.Email.Templates.AccessRequestApproved
{
    public sealed class AccessRequestApprovedMailTemplate : IMailTemplate<AccessRequestApprovedMailVariables>
    {
        public static readonly AccessRequestApprovedMailTemplate Instance = new();

        private AccessRequestApprovedMailTemplate()
        {
        }

        public string ID => "manji-account-setup";
    }
}

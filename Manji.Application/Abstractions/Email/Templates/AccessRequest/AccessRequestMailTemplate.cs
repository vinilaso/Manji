namespace Manji.Application.Abstractions.Email.Templates.AccessRequest
{
    public sealed class AccessRequestMailTemplate : IMailTemplate<AccessRequestMailVariables>
    {
        public static readonly AccessRequestMailTemplate Instance = new();

        private AccessRequestMailTemplate()
        {
        }

        public string ID => "manji-access-request";
    }
}

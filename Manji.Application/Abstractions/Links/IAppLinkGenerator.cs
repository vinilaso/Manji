namespace Manji.Application.Abstractions.Links
{
    public interface IAppLinkGenerator
    {
        string AccessRequestPage(string token);
        string ResetPasswordPage(string email, string token);
        string FilePath(Guid id);
        string GroupPage(Guid id);
    }
}

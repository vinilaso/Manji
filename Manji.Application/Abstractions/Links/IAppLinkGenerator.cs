namespace Manji.Application.Abstractions.Links
{
    public interface IAppLinkGenerator
    {
        string AccessRequestPage(string token);
        string ResetPasswordPage(string token);
        string FilePath(Guid id);
    }
}

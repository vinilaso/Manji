namespace Manji.Application.Abstractions.Email.Templates.ResetPassword
{
    public sealed class ResetPasswordMailTemplate : IMailTemplate<ResetPasswordMailVariables>
    {
        public static readonly ResetPasswordMailTemplate Instance = new();

        private ResetPasswordMailTemplate()
        {
        }

        public string ID => "manji-password-reset";
    }
}

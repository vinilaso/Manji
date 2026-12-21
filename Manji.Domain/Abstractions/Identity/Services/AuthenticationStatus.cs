namespace Manji.Domain.Abstractions.Identity.Services
{
    public enum AuthenticationStatus
    {
        InvalidCredentials,
        LockedOut,
        Success
    }
}

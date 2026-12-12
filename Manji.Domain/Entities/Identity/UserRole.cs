namespace Manji.Domain.Entities.Identity
{
    /// <summary>
    /// Papel do usuário no Manji.
    /// </summary>
    public enum UserRole
    {
        /// <summary>
        /// Usuário comum.
        /// </summary>
        Member,

        /// <summary>
        /// Usuário administrador.
        /// </summary>
        Admin
    }

    public static class UserRoleExtensions
    {
        extension(UserRole role)
        {
            public bool IsAdmin => role is UserRole.Admin;
        }
    }
}

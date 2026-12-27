namespace Manji.Domain.Entities.Identity
{
    /// <summary>
    /// Papel de um usuário dentro de um grupo.
    /// </summary>
    public enum GroupRole
    {
        /// <summary>
        /// Membro: vê e cria coleções e memórias do grupo.
        /// </summary>
        Member,

        /// <summary>
        /// Dono: além do que o membro faz, gerencia o grupo e os membros.
        /// </summary>
        Owner 
    }

    public static class GroupRoleExtensions
    {
        extension(GroupRole role)
        {
            public bool IsOwner => role is GroupRole.Owner;
        }
    }
}

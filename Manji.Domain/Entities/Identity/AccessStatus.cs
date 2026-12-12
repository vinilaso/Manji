namespace Manji.Domain.Entities.Identity
{
    /// <summary>
    /// Status de acesso de um usuário ao Manji.
    /// </summary>
    public enum AccessStatus
    {
        /// <summary>
        /// Fez login e aguarda a decisão de um administrador.
        /// </summary>
        Pending,

        /// <summary>
        /// Acesso aprovado. Pode usar o Manji.
        /// </summary>
        Approved,

        /// <summary>
        /// Acesso recusado por um administrador.
        /// </summary>
        Rejected,

        /// <summary>
        /// Acesso revogado depois de aprovado.
        /// </summary>
        Revoked
    }

    public static class AccessStatusExtensions
    {
        extension(AccessStatus accessStatus)
        {
            public bool HasAccess => accessStatus is AccessStatus.Approved;
        }
    }
}

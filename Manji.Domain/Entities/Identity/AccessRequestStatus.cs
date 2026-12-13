namespace Manji.Domain.Entities.Identity
{
    /// <summary>
    /// Status da solicitação de acesso ao Manji.
    /// </summary>
    public enum AccessRequestStatus
    {
        /// <summary>
        /// Solicitação pendente de aprovação.
        /// </summary>
        Pending,

        /// <summary>
        /// Solicitação aprovada.
        /// </summary>
        Approved,

        /// <summary>
        /// Solicitação recusada.
        /// </summary>
        Rejected
    }
}

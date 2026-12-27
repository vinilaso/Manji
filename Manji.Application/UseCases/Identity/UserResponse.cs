using Manji.Domain.Entities.Identity;

namespace Manji.Application.UseCases.Identity
{
    /// <summary>
    /// Dados de um usuário do Manji.
    /// </summary>
    /// <param name="Id">ID do usuário.</param>
    /// <param name="Name">Nome do usuário, como aparece no aplicativo.</param>
    /// <param name="Email">E-mail do usuário, usado no login.</param>
    /// <param name="Role">Papel do usuário: membro ou administrador.</param>
    /// <param name="CreatedAt">Data e hora (UTC) em que a conta foi criada.</param>
    public sealed record UserResponse(Guid Id, string Name, string Email, UserRole Role, DateTimeOffset CreatedAt)
    {
        public static UserResponse From(User user)
        {
            ArgumentNullException.ThrowIfNull(user);

            return new UserResponse(user.Id, user.FullName, user.Email!, user.Role, user.CreatedAt);
        }
    }
}

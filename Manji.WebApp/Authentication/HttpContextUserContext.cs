using Manji.Application.Abstractions.Identity;
using Manji.Domain.Entities.Identity;
using System.Security.Claims;

namespace Manji.WebApp.Authentication
{
    internal sealed class HttpContextUserContext(IHttpContextAccessor accessor) : IUserContext
    {
        public bool IsAuthenticated => accessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;

        public Guid Id
        {
            get
            {
                Claim claim = GetClaim(ClaimTypes.NameIdentifier);

                return Guid.TryParse(claim.Value, out Guid id)
                    ? id : throw new UnauthorizedAccessException("O token de autenticação não contém um ID de usuário válido.");
            }
        }

        public string Email => GetClaim(ClaimTypes.Email).Value;

        public string Name => GetClaim(ClaimTypes.Name).Value;

        public UserRole Role
        {
            get
            {
                Claim claim = GetClaim(ClaimTypes.Role);

                return Enum.TryParse(claim.Value, out UserRole role)
                    ? role : throw new UnauthorizedAccessException("O token de autenticação não contém um papel de usuário válido.");
            }
        }

        private Claim GetClaim(string claimType)
        {
            return accessor.HttpContext?.User?.FindFirst(claimType)
                ?? throw new UnauthorizedAccessException("O token de autenticação não contém o claim especificado.");
        }
    }
}

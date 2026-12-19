using Manji.Application.Abstractions.Identity;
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

        private Claim GetClaim(string claimType)
        {
            return accessor.HttpContext?.User?.FindFirst(claimType)
                ?? throw new UnauthorizedAccessException("O token de autenticação não contém o claim especificado.");
        }
    }
}

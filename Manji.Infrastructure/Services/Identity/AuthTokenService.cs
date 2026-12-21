using Manji.Application.Abstractions.Identity;
using Manji.Domain.Entities.Identity;
using Manji.Infrastructure.Settings;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Manji.Infrastructure.Services.Identity
{
    internal sealed class AuthTokenService(IOptions<JWTSettings> settings, TimeProvider timeProvider) : IAuthTokenService
    {
        public AuthToken GenerateToken(User user)
        {
            JWTSettings options = settings.Value;

            List<Claim> claims =
            [
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Email, user.Email!),
                new(ClaimTypes.Name, user.FullName!),
                new(ClaimTypes.Role, user.Role.ToString())
            ];

            TimeSpan tokenLifetime = TimeSpan.FromMinutes(options.LifetimeInMinutes);

            SecurityTokenDescriptor descriptor = new()
            {
                Subject = new ClaimsIdentity(claims),
                Expires = timeProvider.GetUtcNow().Add(tokenLifetime).UtcDateTime,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(settings.Value.GetKeyBytes()), SecurityAlgorithms.HmacSha256Signature),
                Issuer = options.Issuer,
                Audience = options.Audience
            };

            JwtSecurityTokenHandler handler = new();
            SecurityToken token = handler.CreateToken(descriptor);

            return new AuthToken(
                Value: handler.WriteToken(token),
                ExpiresAt: token.ValidTo,
                ExpiresInMilliseconds: (long)tokenLifetime.TotalMilliseconds
            );
        }
    }
}

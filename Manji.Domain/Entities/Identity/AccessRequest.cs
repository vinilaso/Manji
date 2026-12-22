using Manji.Domain.Errors.Identity;
using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Entities.Identity
{
    public sealed class AccessRequest : IDomainEntity
    {
        public Guid Id { get; private set; }
        public string Email { get; private set; } = string.Empty;
        public string Name { get; private set; } = string.Empty;
        public DateTimeOffset RequestedAt { get; private set; }
        public AccessRequestStatus Status { get; private set; }
        public DateTimeOffset? DecidedAt { get; private set; }
        public string TokenHash { get; private set; } = string.Empty;

        public bool IsPending => Status is AccessRequestStatus.Pending;

        private AccessRequest()
        {
        }

        public static AccessRequest Create(string email, string name, string tokenHash, DateTimeOffset now)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(email);
            ArgumentException.ThrowIfNullOrWhiteSpace(name);

            return new AccessRequest
            {
                Id = Guid.NewGuid(),
                Email = EmailAddress.Normalize(email),
                Name = name.Trim(),
                RequestedAt = now,
                Status = AccessRequestStatus.Pending,
                TokenHash = tokenHash,
            };
        }

        public void RenewToken(string tokenHash)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(tokenHash);

            if (!IsPending)
                throw new InvalidOperationException("Only a pending access request can have its token renewed.");

            TokenHash = tokenHash;
        }

        public Result Approve(string newToken, DateTimeOffset now)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(newToken);

            Result decision = Decide(AccessRequestStatus.Approved, now);

            if (decision.IsSuccess)
                TokenHash = newToken;

            return decision;
        }

        public Result Reject(DateTimeOffset now)
        {
            return Decide(AccessRequestStatus.Rejected, now);
        }

        private Result Decide(AccessRequestStatus target, DateTimeOffset now)
        {
            if (!IsPending)
                return AccessRequestErrors.InvalidAccessTransition(Status, target);

            Status = target;
            DecidedAt = now;

            return Result.Success();
        }
    }
}

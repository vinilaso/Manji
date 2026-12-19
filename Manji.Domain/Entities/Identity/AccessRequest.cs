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

        public bool IsPending => Status is AccessRequestStatus.Pending;

        public AccessRequest(string email, string name, DateTimeOffset now)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(email);
            ArgumentException.ThrowIfNullOrWhiteSpace(name);

            Id = Guid.NewGuid();
            Email = EmailAddress.Normalize(email);
            Name = name.Trim();
            RequestedAt = now;
            Status = AccessRequestStatus.Pending;
        }

        public Result Approve(DateTimeOffset now)
        {
            return Decide(AccessRequestStatus.Approved, now);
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

        private AccessRequest()
        {
        }
    }
}

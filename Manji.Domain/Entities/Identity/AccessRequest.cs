using Manji.Domain.Errors.Identity;
using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Entities.Identity
{
    public sealed class AccessRequest : IDomainEntity
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public DateTime RequestedAt { get; set; }
        public AccessRequestStatus Status { get; set; }
        public DateTime DecidedAt { get; set; }

        public bool IsPending => Status is AccessRequestStatus.Pending;

        public AccessRequest(string email, string name)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(email);
            ArgumentException.ThrowIfNullOrWhiteSpace(name);

            Id = Guid.NewGuid();
            RequestedAt = DateTime.UtcNow;
            Status = AccessRequestStatus.Pending;
            Name = name;
            Email = email;
        }

        public Result Approve()
        {
            if (!IsPending)
            {
                return AccessRequestErrors.InvalidAccessTransition(Status, AccessRequestStatus.Approved);
            }

            Status = AccessRequestStatus.Approved;
            DecidedAt = DateTime.UtcNow;

            return Result.Success();
        }

        public Result Reject()
        {
            if (!IsPending)
            {
                return AccessRequestErrors.InvalidAccessTransition(Status, AccessRequestStatus.Rejected);
            }

            Status = AccessRequestStatus.Rejected;
            DecidedAt = DateTime.UtcNow;

            return Result.Success();
        }

        private AccessRequest()
        {
        }
    }
}

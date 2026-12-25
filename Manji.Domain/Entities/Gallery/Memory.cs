using Manji.Domain.Entities.Files;
using Manji.Domain.Entities.Identity;
using Manji.Domain.Entities.Music;
using Manji.Domain.Errors.Gallery;
using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Entities.Gallery
{
    public sealed class Memory : IDomainEntity
    {
        public const int MaxCaptionLength = 1000;

        public Guid Id { get; private set; }
        public string? Caption { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }

        public Guid CollectionId { get; private set; }
        public Collection? Collection { get; private set; }

        public Guid FileId { get; private set; }
        public StoredFile? File { get; private set; }

        public Guid? TrackId { get; private set; }
        public Track? Track { get; private set; }

        public Guid CreatedById { get; private set; }
        public User? CreatedBy { get; private set; }

        private Memory()
        {
        }

        public static Result<Memory> Create(Guid collectionId, StoredFile file, Guid? trackId, string? caption, Guid userId, DateTimeOffset now)
        {
            ArgumentNullException.ThrowIfNull(file);

            string? cleanCaption = string.IsNullOrWhiteSpace(caption) ? null : caption.Trim();

            if (cleanCaption?.Length > MaxCaptionLength)
                return MemoryErrors.CaptionTooLong;

            Result attach = file.Attach(userId, FileKind.Any, now);

            if (attach.IsFailure)
                return attach.Error;

            return new Memory
            {
                Id = Guid.NewGuid(),
                CollectionId = collectionId,
                FileId = file.Id,
                File = file,
                TrackId = trackId,
                Caption = cleanCaption,
                CreatedById = userId,
                CreatedAt = now
            };
        }
    }
}

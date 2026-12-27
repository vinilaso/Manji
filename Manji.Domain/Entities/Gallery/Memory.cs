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

            Result<string?> captionResult = NormalizeCaption(caption);

            if (captionResult.IsFailure)
                return captionResult.Error;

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
                Caption = captionResult.Value,
                CreatedById = userId,
                CreatedAt = now
            };
        }

        public Result Update(Guid? trackId, string? caption)
        {
            Result<string?> captionResult = NormalizeCaption(caption);

            if (captionResult.IsFailure)
                return captionResult.Error;

            TrackId = trackId;
            Caption = captionResult.Value;

            return Result.Success();
        }

        private static Result<string?> NormalizeCaption(string? caption)
        {
            if (string.IsNullOrWhiteSpace(caption))
                return Result.Success(default(string));

            string trimmed = caption.Trim();

            if (trimmed.Length > MaxCaptionLength)
                return MemoryErrors.CaptionTooLong;

            return trimmed;
        }
    }
}

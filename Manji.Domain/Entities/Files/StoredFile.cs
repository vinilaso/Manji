using Manji.Domain.Entities.Identity;
using Manji.Domain.Errors.Files;
using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Entities.Files
{
    public sealed class StoredFile : IDomainEntity
    {
        public Guid Id { get; private set; }

        public FileKind Kind { get; private set; }
        public string StoragePath { get; private set; } = string.Empty;
        public string OriginalFileName { get; private set; } = string.Empty;
        public string ContentType { get; private set; } = string.Empty;
        public long SizeInBytes { get; private set; }
        public string Sha256 { get; private set; } = string.Empty;

        public int? Width { get; private set; }
        public int? Height { get; private set; }
        public double? DurationInSeconds { get; private set; }
        public bool? HasAudio { get; private set; }

        public Guid UploadedById { get; private set; }
        public User? UploadedBy { get; private set; }
        public DateTimeOffset UploadedAt { get; private set; }

        public FileStatus Status { get; private set; }
        public DateTimeOffset? AttachedAt { get; private set; }

        public bool IsTemporary => Status is FileStatus.Temporary;

        private StoredFile()
        {
        }

        public static Result<StoredFile> Create(FileDescriptor descriptor, FileMetadata metadata, Guid uploadedById, DateTimeOffset now)
        {
            ArgumentNullException.ThrowIfNull(descriptor);
            ArgumentNullException.ThrowIfNull(metadata);

            Result validation = ValidateDescriptor(descriptor);

            if (validation.IsFailure)
                return validation.Error;

            return new StoredFile
            {
                Id = Guid.NewGuid(),

                Kind = descriptor.Kind,
                StoragePath = descriptor.StoragePath,
                OriginalFileName = descriptor.GetFileNameOrDefault("arquivo"),
                ContentType = descriptor.ContentType,
                SizeInBytes = descriptor.SizeInBytes,
                Sha256 = descriptor.Sha256,

                Width = metadata.Width,
                Height = metadata.Heigth,
                DurationInSeconds = metadata.DurationInSeconds,
                HasAudio = metadata.HasAudio,

                UploadedById = uploadedById,
                UploadedAt = now,
                Status = FileStatus.Temporary
            };
        }

        public Result Attach(Guid userId, FileKind expectedKind, DateTimeOffset now)
        {
            if (UploadedById != userId)
                return StoredFileErrors.NotOwner;

            if (Kind != expectedKind && expectedKind is not FileKind.Any)
                return StoredFileErrors.UnexpectedKind(expectedKind);

            if (!IsTemporary)
                return StoredFileErrors.AlreadyAttached;

            Status = FileStatus.Attached;
            AttachedAt = now;

            return Result.Success();
        }

        private static Result ValidateDescriptor(FileDescriptor descriptor)
        {
            if (string.IsNullOrWhiteSpace(descriptor.StoragePath))
                return StoredFileErrors.StoragePathRequired;

            if (string.IsNullOrWhiteSpace(descriptor.ContentType))
                return StoredFileErrors.ContentTypeRequired;

            if (string.IsNullOrWhiteSpace(descriptor.Sha256))
                return StoredFileErrors.Sha256Required;

            if (descriptor.SizeInBytes < 1)
                return StoredFileErrors.NonPositiveSize;

            return Result.Success();
        }
    }
}

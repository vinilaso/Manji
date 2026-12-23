using Manji.Domain.Entities.Identity;
using Manji.Domain.Errors.Music;
using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Entities.Music
{
    public sealed class Genre : IDomainEntity
    {
        public Guid Id { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public string? ExternalId { get; private set; }

        public Guid? CreatedByUserId { get; private set; }
        public User? CreatedBy {  get; private set; }

        public DateTimeOffset CreatedAt { get; private set; }
        public ResourceOrigin Origin { get; private set; } = ResourceOrigin.None;

        public bool IsManual => Origin is ResourceOrigin.Manual;

        private Genre()
        {
        }

        public static Result<Genre> CreateFromCatalog(string externalId, string title, DateTimeOffset now)
        {
            if (string.IsNullOrWhiteSpace(externalId))
                return GenreErrors.ExternalIdRequired;

            if (string.IsNullOrWhiteSpace(title))
                return GenreErrors.TitleRequired;

            return new Genre
            {
                Id = Guid.NewGuid(),
                ExternalId = externalId.Trim(),
                Title = title.Trim(),
                CreatedAt = now,
                Origin = ResourceOrigin.Catalog
            };
        }

        public static Result<Genre> CreateManual(string title, Guid createdByUserId, DateTimeOffset now)
        {
            if (string.IsNullOrWhiteSpace(title))
                return GenreErrors.TitleRequired;

            return new Genre
            {
                Id = Guid.NewGuid(),
                Title = title.Trim(),
                CreatedByUserId = createdByUserId,
                CreatedAt = now,
                Origin = ResourceOrigin.Manual
            };
        }

        public Result Refresh(string title)
        {
            if (IsManual)
                return GenreErrors.NotFromCatalog;

            if (string.IsNullOrWhiteSpace(title))
                return GenreErrors.TitleRequired;

            Title = title.Trim();

            return Result.Success();
        }

        public Result LinkToCatalog(string externalId)
        {
            if (!IsManual)
                return GenreErrors.AlreadyFromCatalog;

            if (string.IsNullOrWhiteSpace(externalId))
                return GenreErrors.ExternalIdRequired;

            ExternalId = externalId.Trim();
            Origin = ResourceOrigin.Catalog;

            return Result.Success();
        }
    }
}

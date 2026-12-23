using Manji.Domain.Errors.Music;
using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Entities.Music
{
    public sealed class Genre : IDomainEntity
    {
        public Guid Id { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public string? ExternalId { get; private set; }

        private Genre()
        {
        }

        public static Result<Genre> Create(string title, string? externalId = null)
        {
            Result validation = Validate(title);

            if (validation.IsFailure)
                return validation.Error;

            return new Genre
            {
                Id = Guid.NewGuid(),
                Title = title.Trim(),
                ExternalId = externalId
            };
        }

        public Result Renew(string title, string? externalId)
        {
            Result validation = Validate(title);

            if (validation.IsFailure)
                return validation.Error;

            Title = title.Trim();
            ExternalId = externalId;

            return Result.Success();
        }

        private static Result Validate(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return GenreErrors.TitleRequired;

            return Result.Success();
        }
    }
}

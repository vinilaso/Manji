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

        public static Genre Create(string title, string? externalId = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(title);

            return new Genre
            {
                Id = Guid.NewGuid(),
                Title = title,
                ExternalId = externalId
            };
        }

        public void Renew(string title)
        {
            Title = title;
        }
    }
}

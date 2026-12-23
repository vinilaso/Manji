namespace Manji.Domain.Entities.Music
{
    public sealed class Artist : IDomainEntity
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string? ExternalId { get; private set; }
        public string? PictureUrl { get; private set; }

        private Artist()
        {
        }

        public static Artist Create(string name, string? externalId = null, string? pictureUrl = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);

            return new Artist
            {
                Id = Guid.NewGuid(),
                Name = name,
                ExternalId = externalId,
                PictureUrl = pictureUrl
            };
        }

        public void Renew(string? externalId, string? pictureUrl)
        {
            ExternalId = externalId;
            PictureUrl = pictureUrl;
        }
    }
}

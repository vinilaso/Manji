namespace Manji.Domain.Entities.Music
{
    public sealed class FavoriteArtist
    {
        public Guid UserId { get; private set; }

        public Guid ArtistId { get; private set; }
        public Artist? Artist { get; private set; }

        public DateTimeOffset AddedAt { get; private set; }

        private FavoriteArtist()
        {
        }

        internal static FavoriteArtist Create(Guid userId, Guid artistId, DateTimeOffset now)
        {
            return new FavoriteArtist
            {
                UserId = userId,
                ArtistId = artistId,
                AddedAt = now
            };
        }
    }
}

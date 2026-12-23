namespace Manji.Domain.Entities.Music
{
    public sealed class FavoriteGenre
    {
        public Guid UserId { get; private set; }

        public Guid GenreId { get; private set; }
        public Genre? Genre { get; private set; }

        public DateTimeOffset AddedAt { get; private set; }

        private FavoriteGenre()
        {
        }

        internal static FavoriteGenre Create(Guid userId, Guid genreId, DateTimeOffset now)
        {
            return new FavoriteGenre
            {
                UserId = userId,
                GenreId = genreId,
                AddedAt = now
            };
        }
    }
}

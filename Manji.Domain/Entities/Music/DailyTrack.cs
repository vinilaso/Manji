namespace Manji.Domain.Entities.Music
{
    public sealed class DailyTrack : IDomainEntity
    {
        public Guid Id { get; private set; }

        public Guid UserId { get; private set; }
        public DateOnly Date { get; private set; }

        public Guid TrackId { get; private set; }
        public Track? Track { get; private set; }

        public DateTimeOffset GeneratedAt { get; private set; }

        private DailyTrack()
        {
        }

        public static DailyTrack Create(Guid userId, DateOnly date, Guid trackId, DateTimeOffset now)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("The user ID is required.", nameof(userId));

            if (trackId == Guid.Empty)
                throw new ArgumentException("The track ID is required.", nameof(trackId));

            return new DailyTrack
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Date = date,
                TrackId = trackId,
                GeneratedAt = now
            };
        }

        /// <summary>
        /// Troca a música do dia por outra.
        /// </summary>
        public void Replace(Guid trackId, DateTimeOffset now)
        {
            if (trackId == Guid.Empty)
                throw new ArgumentException("The track ID is required.", nameof(trackId));

            TrackId = trackId;
            Track = null;
            GeneratedAt = now;
        }
    }
}

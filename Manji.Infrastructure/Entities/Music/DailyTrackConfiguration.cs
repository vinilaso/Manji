using Manji.Domain.Entities.Identity;
using Manji.Domain.Entities.Music;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Manji.Infrastructure.Entities.Music
{
    internal sealed class DailyTrackConfiguration : AbstractEntityConfiguration<DailyTrack>
    {
        internal override Module Module => Module.Music;

        internal override string TableName => "DAILY_TRACKS";

        protected override void ConfigureEntity(EntityTypeBuilder<DailyTrack> builder)
        {
            builder.HasKey(dailyTrack => dailyTrack.Id);

            builder.Property(dailyTrack => dailyTrack.Id)
                .ValueGeneratedNever()
                .IsRequired();

            builder.Property(dailyTrack => dailyTrack.Date)
                .IsRequired();

            builder.Property(dailyTrack => dailyTrack.GeneratedAt)
                .ValueGeneratedNever()
                .IsRequired();

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(dailyTrack => dailyTrack.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(dailyTrack => dailyTrack.Track)
                .WithMany()
                .HasForeignKey(dailyTrack => dailyTrack.TrackId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(dailyTrack => new { dailyTrack.UserId, dailyTrack.Date })
                .IsUnique();

            builder.HasIndex(dailyTrack => dailyTrack.TrackId);
        }
    }
}

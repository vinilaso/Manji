using Manji.Domain.Entities.Music;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Manji.Infrastructure.Entities.Music
{
    internal sealed class TrackConfiguration : AbstractEntityConfiguration<Track>
    {
        internal override Module Module => Module.Music;

        internal override string TableName => "TRACKS";

        protected override void ConfigureEntity(EntityTypeBuilder<Track> builder)
        {
            builder.HasKey(track => track.Id);

            builder.Property(track => track.Id)
                .ValueGeneratedNever()
                .IsRequired();

            builder.Property(track => track.Title)
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(track => track.ExternalId)
                .HasMaxLength(64);

            builder.Property(track => track.Url)
                .HasMaxLength(2048)
                .IsUnicode(false);

            builder.Property(track => track.PreviewUrl)
                .HasMaxLength(2048)
                .IsUnicode(false);

            builder.Property(track => track.DurationInSeconds);

            builder.Property(track => track.Origin)
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            builder.Property(track => track.CreatedAt)
                .ValueGeneratedNever()
                .IsRequired();

            builder.HasOne(track => track.Artist)
                .WithMany()
                .HasForeignKey(track => track.ArtistId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(track => track.Album)
                .WithMany()
                .HasForeignKey(track => track.AlbumId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(track => track.CreatedBy)
                .WithMany()
                .HasForeignKey(track => track.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(track => track.ExternalId)
                .IsUnique()
                .HasFilter("[ORIGIN] = 'Catalog'");

            builder.HasIndex(track => new { track.ArtistId, track.Title })
                .IsUnique()
                .HasFilter("[ORIGIN] = 'Manual'");

            builder.HasIndex(track => track.ArtistId);

            builder.HasIndex(track => track.AlbumId);

            builder.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_TRACKS_ORIGIN_EXTERNAL_ID",
                    "([ORIGIN] = 'Catalog' AND [EXTERNAL_ID] IS NOT NULL AND [URL] IS NOT NULL) OR ([ORIGIN] = 'Manual' AND [EXTERNAL_ID] IS NULL)");

                table.HasCheckConstraint(
                    "CK_TRACKS_DURATION_IN_SECONDS",
                    "[DURATION_IN_SECONDS] IS NULL OR [DURATION_IN_SECONDS] >= 0");
            });
        }
    }
}

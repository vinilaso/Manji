using Manji.Domain.Entities.Music;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Manji.Infrastructure.Entities.Music
{
    internal sealed class ArtistConfiguration : AbstractEntityConfiguration<Artist>
    {
        internal override Module Module => Module.Music;

        internal override string TableName => "ARTISTS";

        protected override void ConfigureEntity(EntityTypeBuilder<Artist> builder)
        {
            builder.HasKey(artist => artist.Id);

            builder.Property(artist => artist.Id)
                .ValueGeneratedNever()
                .IsRequired();

            builder.Property(artist => artist.Name)
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(artist => artist.ExternalId)
                .HasMaxLength(64);

            builder.Property(artist => artist.PictureUrl)
                .HasMaxLength(2048)
                .IsUnicode(false);

            builder.Property(artist => artist.Origin)
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            builder.Property(artist => artist.CreatedAt)
                .ValueGeneratedNever()
                .IsRequired();

            builder.HasOne(artist => artist.CreatedBy)
                .WithMany()
                .HasForeignKey(artist => artist.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(artist => artist.ExternalId)
                .IsUnique()
                .HasFilter("[ORIGIN] = 'Catalog'");

            builder.HasIndex(artist => artist.Name)
                .IsUnique()
                .HasFilter("[ORIGIN] = 'Manual'");

            builder.ToTable(table => table.HasCheckConstraint(
                "CK_ARTISTS_ORIGIN_EXTERNAL_ID",
                "([ORIGIN] = 'Catalog' AND [EXTERNAL_ID] IS NOT NULL) OR ([ORIGIN] = 'Manual' AND [EXTERNAL_ID] IS NULL)")
            );
        }
    }
}

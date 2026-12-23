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

            builder.HasIndex(artist => artist.ExternalId)
                .IsUnique()
                .HasFilter("[EXTERNAL_ID] IS NOT NULL");
        }
    }
}

using Manji.Domain.Entities.Music;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Manji.Infrastructure.Entities.Music
{
    internal sealed class FavoriteArtistConfiguration : AbstractEntityConfiguration<FavoriteArtist>
    {
        internal override Module Module => Module.Music;

        internal override string TableName => "FAVORITE_ARTISTS";

        protected override void ConfigureEntity(EntityTypeBuilder<FavoriteArtist> builder)
        {
            builder.HasKey(favorite => new { favorite.UserId, favorite.ArtistId });

            builder.Property(favorite => favorite.UserId)
                .ValueGeneratedNever()
                .IsRequired();

            builder.Property(favorite => favorite.ArtistId)
                .ValueGeneratedNever()
                .IsRequired();

            builder.HasOne(favorite => favorite.Artist)
                .WithMany()
                .HasForeignKey(favorite => favorite.ArtistId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(favorite => favorite.ArtistId);
        }
    }
}

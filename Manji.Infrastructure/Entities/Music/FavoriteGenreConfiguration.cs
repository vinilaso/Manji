using Manji.Domain.Entities.Music;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Manji.Infrastructure.Entities.Music
{
    internal sealed class FavoriteGenreConfiguration : AbstractEntityConfiguration<FavoriteGenre>
    {
        internal override Module Module => Module.Music;

        internal override string TableName => "FAVORITE_GENRES";

        protected override void ConfigureEntity(EntityTypeBuilder<FavoriteGenre> builder)
        {
            builder.HasKey(favorite => new { favorite.UserId, favorite.GenreId });

            builder.Property(favorite => favorite.UserId)
                .ValueGeneratedNever()
                .IsRequired();

            builder.Property(favorite => favorite.GenreId)
                .ValueGeneratedNever()
                .IsRequired();

            builder.HasOne(favorite => favorite.Genre)
                .WithMany()
                .HasForeignKey(favorite => favorite.GenreId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(favorite => favorite.GenreId);
        }
    }
}

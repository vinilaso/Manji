using Manji.Domain.Entities.Music;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Manji.Infrastructure.Entities.Music
{
    internal sealed class AlbumConfiguration : AbstractEntityConfiguration<Album>
    {
        internal override Module Module => Module.Music;

        internal override string TableName => "ALBUMS";

        protected override void ConfigureEntity(EntityTypeBuilder<Album> builder)
        {
            builder.HasKey(album => album.Id);

            builder.Property(album => album.Id)
                .ValueGeneratedNever()
                .IsRequired();

            builder.Property(album => album.Title)
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(album => album.ExternalId)
                .HasMaxLength(64);

            builder.Property(album => album.PictureUrl)
                .HasMaxLength(2048)
                .IsUnicode(false);

            builder.Property(album => album.Origin)
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            builder.Property(album => album.CreatedAt)
                .ValueGeneratedNever()
                .IsRequired();

            builder.HasOne(album => album.CreatedBy)
                .WithMany()
                .HasForeignKey(album => album.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(album => album.ExternalId)
                .IsUnique()
                .HasFilter("[ORIGIN] = 'Catalog'");

            builder.ToTable(table => table.HasCheckConstraint(
                "CK_ALBUMS_ORIGIN_EXTERNAL_ID",
                "([ORIGIN] = 'Catalog' AND [EXTERNAL_ID] IS NOT NULL) OR ([ORIGIN] = 'Manual' AND [EXTERNAL_ID] IS NULL)")
            );
        }
    }
}

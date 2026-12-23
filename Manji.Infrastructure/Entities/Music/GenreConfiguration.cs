using Manji.Domain.Entities.Music;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Manji.Infrastructure.Entities.Music
{
    internal sealed class GenreConfiguration : AbstractEntityConfiguration<Genre>
    {
        internal override Module Module => Module.Music;

        internal override string TableName => "GENRES";

        protected override void ConfigureEntity(EntityTypeBuilder<Genre> builder)
        {
            builder.HasKey(genre => genre.Id);

            builder.Property(genre => genre.Id)
                .ValueGeneratedNever()
                .IsRequired();

            builder.Property(genre => genre.Title)
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(genre => genre.ExternalId)
                .HasMaxLength(64);

            builder.Property(genre => genre.Origin)
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            builder.Property(genre => genre.CreatedAt)
                .ValueGeneratedNever()
                .IsRequired();

            builder.HasOne(genre => genre.CreatedBy)
                .WithMany()
                .HasForeignKey(genre => genre.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(genre => genre.Title)
                .IsUnique();

            builder.HasIndex(genre => genre.ExternalId)
                .IsUnique()
                .HasFilter("[ORIGIN] = 'Catalog'");

            builder.ToTable(table => table.HasCheckConstraint(
                "CK_GENRES_ORIGIN_EXTERNAL_ID",
                "([ORIGIN] = 'Catalog' AND [EXTERNAL_ID] IS NOT NULL) OR ([ORIGIN] = 'Manual' AND [EXTERNAL_ID] IS NULL)"));
        }
    }
}

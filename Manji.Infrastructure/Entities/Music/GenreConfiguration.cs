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
                .HasMaxLength(64)
                .IsRequired();

            builder.HasIndex(genre => genre.Title)
                .IsUnique();

            builder.HasIndex(genre => genre.ExternalId)
                .IsUnique()
                .HasFilter("[EXTERNAL_ID] IS NOT NULL");
        }
    }
}

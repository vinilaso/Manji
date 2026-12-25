using Manji.Domain.Entities.Gallery;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Manji.Infrastructure.Entities.Gallery
{
    internal sealed class MemoryConfiguration : AbstractEntityConfiguration<Memory>
    {
        internal override Module Module => Module.Gallery;

        internal override string TableName => "MEMORIES";

        protected override void ConfigureEntity(EntityTypeBuilder<Memory> builder)
        {
            builder.HasKey(memory => memory.Id);

            builder.Property(memory => memory.Id)
                .ValueGeneratedNever()
                .IsRequired();

            builder.Property(memory => memory.Caption)
                .HasMaxLength(Memory.MaxCaptionLength);

            builder.Property(memory => memory.CreatedAt)
                .ValueGeneratedNever()
                .IsRequired();

            builder.HasOne(memory => memory.Collection)
                .WithMany()
                .HasForeignKey(memory => memory.CollectionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(memory => memory.File)
                .WithOne()
                .HasForeignKey<Memory>(memory => memory.FileId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(memory => memory.Track)
                .WithMany()
                .HasForeignKey(memory => memory.TrackId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(memory => memory.CreatedBy)
                .WithMany()
                .HasForeignKey(memory => memory.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(memory => new { memory.CollectionId, memory.CreatedAt });
        }
    }
}

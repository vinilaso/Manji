using Manji.Domain.Entities.Gallery;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Manji.Infrastructure.Entities.Gallery
{
    internal sealed class CollectionConfiguration : AbstractEntityConfiguration<Collection>
    {
        internal override Module Module => Module.Gallery;

        internal override string TableName => "COLLECTIONS";

        protected override void ConfigureEntity(EntityTypeBuilder<Collection> builder)
        {
            builder.HasKey(collection => collection.Id);

            builder.Property(collection => collection.Id)
                .ValueGeneratedNever()
                .IsRequired();

            builder.Property(collection => collection.Name)
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(collection => collection.Description)
                .HasMaxLength(2000);

            builder.Property(collection => collection.CreatedAt)
                .ValueGeneratedNever()
                .IsRequired();

            builder.HasOne(collection => collection.CreatedBy)
                .WithMany()
                .HasForeignKey(collection => collection.CreatedById);

            builder.HasOne(collection => collection.Group)
                .WithMany()
                .HasForeignKey(collection => collection.GroupId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(collection => collection.Memories)
                .WithOne(memory => memory.Collection)
                .HasForeignKey(memory => memory.CollectionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(collection => collection.Memories)
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.HasIndex(collection => new { collection.GroupId, collection.Name })
                .IsUnique()
                .HasFilter(null);
        }
    }
}

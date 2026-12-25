using Manji.Domain.Entities.Files;
using Manji.Domain.Entities.Identity;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Manji.Infrastructure.Entities.Files
{
    internal sealed class StoredFileConfiguration : AbstractEntityConfiguration<StoredFile>
    {
        internal override Module Module => Module.Files;

        internal override string TableName => "STORED_FILES";

        protected override void ConfigureEntity(EntityTypeBuilder<StoredFile> builder)
        {
            builder.HasKey(file => file.Id);

            builder.Property(file => file.Id)
                .ValueGeneratedNever()
                .IsRequired();

            builder.Property(file => file.Kind)
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            builder.Property(file => file.StoragePath)
                .HasMaxLength(260)
                .IsUnicode(false)
                .IsRequired();

            builder.Property(file => file.OriginalFileName)
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(file => file.ContentType)
                .HasMaxLength(100)
                .IsUnicode(false)
                .IsRequired();

            builder.Property(file => file.SizeInBytes)
                .IsRequired();

            builder.Property(file => file.Sha256)
                .HasMaxLength(64)
                .IsUnicode(false)
                .IsFixedLength()
                .IsRequired();

            builder.Property(file => file.Status)
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            builder.Property(file => file.UploadedAt)
                .ValueGeneratedNever()
                .IsRequired();

            builder.HasOne(file => file.UploadedBy)
                .WithMany()
                .HasForeignKey(file => file.UploadedById)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(file => file.StoragePath)
                .IsUnique();

            builder.HasIndex(file => new { file.Status, file.UploadedAt });

            builder.HasIndex(file => new { file.UploadedById, file.Sha256 });

            builder.ToTable(table => table.HasCheckConstraint(
                "CK_FILES_STORED_FILES_SIZE_IN_BYTES",
                "[SIZE_IN_BYTES] > 0"));
        }
    }
}
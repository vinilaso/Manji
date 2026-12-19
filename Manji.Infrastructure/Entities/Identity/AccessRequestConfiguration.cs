using Manji.Domain.Entities.Identity;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Manji.Infrastructure.Entities.Identity
{
    internal sealed class AccessRequestConfiguration : AbstractEntityConfiguration<AccessRequest>
    {
        internal override Module Module => Module.Identity;

        internal override string TableName => "ACCESS_REQUESTS";

        protected override void ConfigureEntity(EntityTypeBuilder<AccessRequest> builder)
        {
            builder.HasKey(request => request.Id);

            builder.Property(request => request.Id)
                .ValueGeneratedNever()
                .IsRequired();

            builder.Property(request => request.Email)
                .HasMaxLength(256)
                .IsRequired();

            builder.Property(request => request.Name)
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(request => request.RequestedAt)
                .IsRequired();

            builder.Property(request => request.Status)
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            builder.Property(request => request.TokenHash)
                .HasMaxLength(64)
                .IsFixedLength()
                .IsUnicode(false)
                .IsRequired();

            builder.Property(request => request.DecidedAt);

            builder.HasIndex(request => request.TokenHash)
                .IsUnique();
        }
    }
}

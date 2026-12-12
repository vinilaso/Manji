using Manji.Domain.Entities.Identity;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Manji.Infrastructure.Entities.Identity
{
    internal sealed class UserConfiguration : AbstractEntityConfiguration<User>
    {
        internal override Module Module => Module.Identity;

        internal override string TableName => "USERS";

        protected override void ConfigureEntity(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(user => user.Id);

            builder.Property(user => user.Id)
                .ValueGeneratedNever()
                .IsRequired();

            builder.Property(user => user.FullName)
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(user => user.Role)
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            builder.Property(user => user.AccessStatus)
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            builder.Property(user => user.CreatedAt)
                .ValueGeneratedNever()
                .IsRequired();
        }
    }
}

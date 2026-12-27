using Manji.Domain.Entities.Identity;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Manji.Infrastructure.Entities.Identity
{
    internal sealed class GroupMemberConfiguration : AbstractEntityConfiguration<GroupMember>
    {
        internal override Module Module => Module.Identity;

        internal override string TableName => "GROUP_MEMBERS";

        protected override void ConfigureEntity(EntityTypeBuilder<GroupMember> builder)
        {
            builder.HasKey(member => new { member.GroupId, member.UserId });

            builder.Property(member => member.GroupId)
                .ValueGeneratedNever()
                .IsRequired();

            builder.Property(member => member.UserId)
                .ValueGeneratedNever()
                .IsRequired();

            builder.Property(member => member.Role)
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            builder.Property(member => member.JoinedAt)
                .ValueGeneratedNever()
                .IsRequired();

            builder.HasOne(member => member.User)
                .WithMany()
                .HasForeignKey(member => member.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(member => member.UserId);
        }
    }
}

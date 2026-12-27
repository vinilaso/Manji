using Manji.Domain.Entities.Identity;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Manji.Infrastructure.Entities.Identity
{
    internal sealed class GroupConfiguration : AbstractEntityConfiguration<Group>
    {
        internal override Module Module => Module.Identity;

        internal override string TableName => "GROUPS";

        protected override void ConfigureEntity(EntityTypeBuilder<Group> builder)
        {
            builder.HasKey(group => group.Id);

            builder.Property(group => group.Id)
                .ValueGeneratedNever()
                .IsRequired();

            builder.Property(group => group.Name)
                .HasMaxLength(Group.MaxNameLength)
                .IsRequired();

            builder.Property(group => group.CreatedAt)
                .ValueGeneratedNever()
                .IsRequired();

            builder.HasOne(group => group.CreatedBy)
                .WithMany()
                .HasForeignKey(group => group.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(group => group.Members)
                .WithOne()
                .HasForeignKey(member => member.GroupId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(group => group.Members)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}

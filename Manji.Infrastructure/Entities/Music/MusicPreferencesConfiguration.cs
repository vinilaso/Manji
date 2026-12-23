using Manji.Domain.Entities.Identity;
using Manji.Domain.Entities.Music;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Manji.Infrastructure.Entities.Music
{
    internal sealed class MusicPreferencesConfiguration : AbstractEntityConfiguration<MusicPreferences>
    {
        internal override Module Module => Module.Music;

        internal override string TableName => "PREFERENCES";

        protected override void ConfigureEntity(EntityTypeBuilder<MusicPreferences> builder)
        {
            builder.HasKey(preferences => preferences.UserId);

            builder.Property(preferences => preferences.UserId)
                .ValueGeneratedNever()
                .IsRequired();

            builder.Property(preferences => preferences.UpdatedAt)
                .ValueGeneratedNever()
                .IsRequired();

            builder.Ignore(preferences => preferences.IsEmpty);

            builder.HasOne<User>()
                .WithOne()
                .HasForeignKey<MusicPreferences>(preferences => preferences.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(preferences => preferences.Artists)
                .WithOne()
                .HasForeignKey(favorite => favorite.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(preferences => preferences.Genres)
                .WithOne()
                .HasForeignKey(favorite => favorite.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(preferences => preferences.Artists)
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.Navigation(preferences => preferences.Genres)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
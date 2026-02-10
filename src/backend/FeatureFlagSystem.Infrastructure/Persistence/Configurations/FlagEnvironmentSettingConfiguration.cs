using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UnoSquare.FeatureFlagSystem.Domain.Entities;

namespace UnoSquare.FeatureFlagSystem.Infrastructure.Persistence.Configurations;

public class FlagEnvironmentSettingConfiguration : IEntityTypeConfiguration<FlagEnvironmentSetting>
{
    public void Configure(EntityTypeBuilder<FlagEnvironmentSetting> builder)
    {
        builder.ToTable("FlagEnvironmentSettings");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.IsEnabled)
            .IsRequired();

        builder.Property(x => x.RolloutPercentage)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(x => x.TargetedUserIds)
            .HasMaxLength(4000);

        builder.Property(x => x.TargetedEmails)
            .HasMaxLength(4000);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .IsRequired();

        // Relationships
        builder.HasOne(x => x.FeatureFlag)
            .WithMany(x => x.EnvironmentSettings)
            .HasForeignKey(x => x.FeatureFlagId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Environment)
            .WithMany()
            .HasForeignKey(x => x.EnvironmentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Unique constraint: one setting per flag per environment
        builder.HasIndex(x => new { x.FeatureFlagId, x.EnvironmentId })
            .IsUnique();
    }
}

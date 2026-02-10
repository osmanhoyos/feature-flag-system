using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace UnoSquare.FeatureFlagSystem.Infrastructure.Persistence.Configurations;

/// <summary>
/// Entity configuration for Environment
/// </summary>
public class EnvironmentConfiguration : IEntityTypeConfiguration<Domain.Entities.Environment>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Environment> builder)
    {
        builder.ToTable("Environments");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Key)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(e => e.Key)
            .IsUnique();

        builder.Property(e => e.Description)
            .HasMaxLength(500);
    }
}

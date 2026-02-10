using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UnoSquare.FeatureFlagSystem.Domain.Entities;

namespace UnoSquare.FeatureFlagSystem.Infrastructure.Persistence.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("AuditLogs");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.EntityType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(a => a.EntityId)
            .IsRequired();

        builder.Property(a => a.Action)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(a => a.UserId)
            .HasMaxLength(100);

        builder.Property(a => a.UserName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(a => a.Timestamp)
            .IsRequired();

        builder.Property(a => a.Changes)
            .HasColumnType("nvarchar(max)");

        builder.Property(a => a.IpAddress)
            .HasMaxLength(50);

        builder.Property(a => a.UserAgent)
            .HasMaxLength(500);

        builder.Property(a => a.EnvironmentKey)
            .HasMaxLength(50);

        builder.Property(a => a.CorrelationId);

        // Indexes for performance
        builder.HasIndex(a => a.EntityId);
        builder.HasIndex(a => a.UserName);
        builder.HasIndex(a => a.Timestamp);
        builder.HasIndex(a => a.EnvironmentKey);
        builder.HasIndex(a => a.CorrelationId);
    }
}

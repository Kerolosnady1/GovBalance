using GovBalance.Infrastructure.Identity;
using GovBalance.Infrastructure.Persistence.Infra;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GovBalance.Infrastructure.Persistence.Configurations;

public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> builder)
    {
        builder.ToTable("Users", "infra");
        builder.Property(x => x.FullName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.IsActive).HasDefaultValue(true);

        builder.HasOne(x => x.AssignedGovernorate)
            .WithMany()
            .HasForeignKey(x => x.AssignedGovernorateId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Infra_Users_Governorate");

        builder.HasOne(x => x.AssignedInstitution)
            .WithMany()
            .HasForeignKey(x => x.AssignedInstitutionId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Infra_Users_Institution");
    }
}

public class AppRoleConfiguration : IEntityTypeConfiguration<AppRole>
{
    public void Configure(EntityTypeBuilder<AppRole> builder)
    {
        builder.ToTable("Roles", "infra");
        builder.Property(x => x.Description).HasMaxLength(255);
    }
}

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshTokens", "infra");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Token).HasMaxLength(256).IsRequired();
        builder.HasIndex(x => x.Token).IsUnique();

        builder.HasOne(x => x.User)
            .WithMany(u => u.RefreshTokens)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("AuditLogs", "infra");
        builder.HasKey(x => x.AuditLogId);
        builder.Property(x => x.AuditLogId).UseIdentityColumn();
        builder.Property(x => x.UserEmail).HasMaxLength(256);
        builder.Property(x => x.UserRole).HasMaxLength(100);
        builder.Property(x => x.Action).HasMaxLength(50).IsRequired();
        builder.Property(x => x.EntityName).HasMaxLength(100).IsRequired();
        builder.Property(x => x.EntityId).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Summary).HasMaxLength(500);
        builder.Property(x => x.IpAddress).HasMaxLength(64);
        builder.HasIndex(x => x.TimestampUtc);
        builder.HasIndex(x => new { x.EntityName, x.EntityId });
    }
}

public class SystemSettingConfiguration : IEntityTypeConfiguration<SystemSetting>
{
    public void Configure(EntityTypeBuilder<SystemSetting> builder)
    {
        builder.ToTable("SystemSettings", "infra");
        builder.HasKey(x => x.SettingKey);
        builder.Property(x => x.SettingKey).HasMaxLength(100);
        builder.Property(x => x.SettingValueJson).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.Property(x => x.UpdatedBy).HasMaxLength(256);
    }
}

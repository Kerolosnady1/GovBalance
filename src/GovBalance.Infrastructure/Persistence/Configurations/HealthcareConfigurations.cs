using GovBalance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GovBalance.Infrastructure.Persistence.Configurations;

public class SurgeryTypeConfiguration : IEntityTypeConfiguration<SurgeryType>
{
    public void Configure(EntityTypeBuilder<SurgeryType> builder)
    {
        builder.ToTable("Surgery_Type", "dbo");
        builder.HasKey(x => x.SurgeryTypeId);

        builder.Property(x => x.SurgeryTypeId)
            .HasColumnName("SurgeryTypeID")
            .UseIdentityColumn();

        builder.Property(x => x.SurgeryTypeName)
            .HasColumnName("SurgeryTypeName")
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(x => x.SurgeryTypeName)
            .IsUnique()
            .HasDatabaseName("UQ_Surgery_Type_Name");
    }
}

public class SurgeryOutcomeConfiguration : IEntityTypeConfiguration<SurgeryOutcome>
{
    public void Configure(EntityTypeBuilder<SurgeryOutcome> builder)
    {
        builder.ToTable("Surgery_Outcome", "dbo");
        builder.HasKey(x => x.OutcomeId);

        builder.Property(x => x.OutcomeId)
            .HasColumnName("OutcomeID")
            .UseIdentityColumn();

        builder.Property(x => x.OutcomeName)
            .HasColumnName("OutcomeName")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasColumnName("Description")
            .HasMaxLength(255);

        builder.HasIndex(x => x.OutcomeName)
            .IsUnique()
            .HasDatabaseName("UQ_Surgery_Outcome_Name");
    }
}

public class SurgeryConfiguration : IEntityTypeConfiguration<Surgery>
{
    public void Configure(EntityTypeBuilder<Surgery> builder)
    {
        builder.ToTable("Surgery", "dbo");
        builder.HasKey(x => x.SurgeryId);

        builder.Property(x => x.SurgeryId)
            .HasColumnName("SurgeryID")
            .UseIdentityColumn();

        builder.Property(x => x.SurgeryDate)
            .HasColumnName("SurgeryDate")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.InstitutionServiceId)
            .HasColumnName("Ins_S_ID")
            .IsRequired();

        builder.Property(x => x.SurgeryTypeId)
            .HasColumnName("SurgeryTypeID")
            .IsRequired();

        builder.Property(x => x.OutcomeId)
            .HasColumnName("OutcomeID")
            .IsRequired();

        builder.HasIndex(x => x.SurgeryDate).HasDatabaseName("IX_Surgery_SurgeryDate");
        builder.HasIndex(x => x.InstitutionServiceId).HasDatabaseName("IX_Surgery_Ins_S_ID");
        builder.HasIndex(x => x.SurgeryTypeId).HasDatabaseName("IX_Surgery_SurgeryTypeID");
        builder.HasIndex(x => x.OutcomeId).HasDatabaseName("IX_Surgery_OutcomeID");

        builder.HasOne(x => x.InstitutionService)
            .WithMany(s => s.Surgeries)
            .HasForeignKey(x => x.InstitutionServiceId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Surgery_Institution_service");

        builder.HasOne(x => x.SurgeryType)
            .WithMany(t => t.Surgeries)
            .HasForeignKey(x => x.SurgeryTypeId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Surgery_Surgery_Type");

        builder.HasOne(x => x.SurgeryOutcome)
            .WithMany(o => o.Surgeries)
            .HasForeignKey(x => x.OutcomeId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Surgery_Surgery_Outcome");
    }
}

using GovBalance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GovBalance.Infrastructure.Persistence.Configurations;

public class PerformanceMetricConfiguration : IEntityTypeConfiguration<PerformanceMetric>
{
    public void Configure(EntityTypeBuilder<PerformanceMetric> builder)
    {
        builder.ToTable("Performance_Metric", "dbo");
        builder.HasKey(x => x.MetricId);

        builder.Property(x => x.MetricId)
            .HasColumnName("Metric_ID")
            .UseIdentityColumn();

        builder.Property(x => x.MetricName)
            .HasColumnName("Metric_Name")
            .HasMaxLength(100)
            .IsRequired();

        // Physical database column remains Performance per docs/GovBalance.sql; exposed as Description in C#/API.
        builder.Property(x => x.Description)
            .HasColumnName("Performance")
            .HasMaxLength(100);

        builder.Property(x => x.UnitOfMeasure)
            .HasColumnName("UnitOfMeasure")
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(x => x.MetricName)
            .IsUnique()
            .HasDatabaseName("UQ_Performance_Metric_Name");
    }
}

public class ReportingPeriodConfiguration : IEntityTypeConfiguration<ReportingPeriod>
{
    public void Configure(EntityTypeBuilder<ReportingPeriod> builder)
    {
        builder.ToTable("Reporting_Period", "dbo", t =>
        {
            t.HasCheckConstraint("CK_Reporting_Period_Dates", "[End_Date] >= [Start_Date]");
        });

        builder.HasKey(x => x.PeriodId);

        builder.Property(x => x.PeriodId)
            .HasColumnName("Period_ID")
            .UseIdentityColumn();

        builder.Property(x => x.PeriodName)
            .HasColumnName("Period_Name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.StartDate)
            .HasColumnName("Start_Date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.EndDate)
            .HasColumnName("End_Date")
            .HasColumnType("date")
            .IsRequired();

        builder.HasIndex(x => x.PeriodName)
            .IsUnique()
            .HasDatabaseName("UQ_Reporting_Period_Name");
    }
}

public class StatisticalRecordConfiguration : IEntityTypeConfiguration<StatisticalRecord>
{
    public void Configure(EntityTypeBuilder<StatisticalRecord> builder)
    {
        builder.ToTable("Statistical_Record", "dbo");
        builder.HasKey(x => x.RecordId);

        builder.Property(x => x.RecordId)
            .HasColumnName("Record_ID")
            .UseIdentityColumn();

        builder.Property(x => x.MetricValue)
            .HasColumnName("Metric_Value")
            .HasColumnType("decimal(12,2)")
            .IsRequired();

        builder.Property(x => x.InstitutionServiceId)
            .HasColumnName("Ins_S_ID")
            .IsRequired();

        builder.Property(x => x.MetricId)
            .HasColumnName("Metric_ID")
            .IsRequired();

        builder.Property(x => x.PeriodId)
            .HasColumnName("Period_id")
            .IsRequired();

        builder.HasIndex(x => new { x.InstitutionServiceId, x.MetricId, x.PeriodId })
            .IsUnique()
            .HasDatabaseName("UQ_Statistical_Record_Service_Metric_Period");

        builder.HasIndex(x => x.MetricId).HasDatabaseName("IX_Statistical_Record_Metric_ID");
        builder.HasIndex(x => x.PeriodId).HasDatabaseName("IX_Statistical_Record_Period_id");

        builder.HasOne(x => x.InstitutionService)
            .WithMany(s => s.StatisticalRecords)
            .HasForeignKey(x => x.InstitutionServiceId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_Statistical_Record_Institution_service");

        builder.HasOne(x => x.PerformanceMetric)
            .WithMany(m => m.StatisticalRecords)
            .HasForeignKey(x => x.MetricId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Statistical_Record_Performance_Metric");

        builder.HasOne(x => x.ReportingPeriod)
            .WithMany(p => p.StatisticalRecords)
            .HasForeignKey(x => x.PeriodId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Statistical_Record_Reporting_Period");
    }
}

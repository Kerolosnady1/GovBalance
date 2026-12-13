using GovBalance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GovBalance.Infrastructure.Persistence.Configurations;

public class PoliceReportConfiguration : IEntityTypeConfiguration<PoliceReport>
{
    public void Configure(EntityTypeBuilder<PoliceReport> builder)
    {
        builder.ToTable("Police_Report", "dbo", t =>
        {
            t.HasCheckConstraint(
                "CK_Police_Report_Status",
                "[ReportStatus] IN ('Resolved', 'Under Investigation', 'Unresolved')");
        });

        builder.HasKey(x => x.PoliceReportId);

        builder.Property(x => x.PoliceReportId)
            .HasColumnName("PoliceReport_ID")
            .UseIdentityColumn();

        builder.Property(x => x.ReportDate)
            .HasColumnName("ReportDate")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.ReportCategory)
            .HasColumnName("ReportCategory")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.ReportStatus)
            .HasColumnName("ReportStatus")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.InstitutionServiceId)
            .HasColumnName("Ins_S_ID")
            .IsRequired();

        builder.HasIndex(x => x.ReportDate).HasDatabaseName("IX_Police_Report_ReportDate");
        builder.HasIndex(x => x.ReportStatus).HasDatabaseName("IX_Police_Report_ReportStatus");
        builder.HasIndex(x => x.InstitutionServiceId).HasDatabaseName("IX_Police_Report_Ins_S_ID");

        builder.HasOne(x => x.InstitutionService)
            .WithMany(s => s.PoliceReports)
            .HasForeignKey(x => x.InstitutionServiceId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Police_Report_Institution_service");
    }
}

public class AmbulanceIncidentConfiguration : IEntityTypeConfiguration<AmbulanceIncident>
{
    public void Configure(EntityTypeBuilder<AmbulanceIncident> builder)
    {
        builder.ToTable("Ambulance_Incident", "dbo", t =>
        {
            t.HasCheckConstraint(
                "CK_Ambulance_Incident_ResponseTime",
                "[ResponseTime_Minutes] IS NULL OR [ResponseTime_Minutes] >= 0");
            t.HasCheckConstraint(
                "CK_Ambulance_Incident_Status",
                "[IncidentStatus] IN ('Completed', 'Cancelled', 'Unable to Respond')");
        });

        builder.HasKey(x => x.IncidentId);

        builder.Property(x => x.IncidentId)
            .HasColumnName("Incident_ID")
            .UseIdentityColumn();

        builder.Property(x => x.IncidentDate)
            .HasColumnName("IncidentDate")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.IncidentType)
            .HasColumnName("IncidentType")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.ResponseTimeMinutes)
            .HasColumnName("ResponseTime_Minutes")
            .HasColumnType("decimal(6,2)");

        builder.Property(x => x.IncidentStatus)
            .HasColumnName("IncidentStatus")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.InstitutionServiceId)
            .HasColumnName("Ins_S_ID")
            .IsRequired();

        builder.HasIndex(x => x.IncidentDate).HasDatabaseName("IX_Ambulance_Incident_IncidentDate");
        builder.HasIndex(x => x.IncidentStatus).HasDatabaseName("IX_Ambulance_Incident_IncidentStatus");
        builder.HasIndex(x => x.InstitutionServiceId).HasDatabaseName("IX_Ambulance_Incident_Ins_S_ID");

        builder.HasOne(x => x.InstitutionService)
            .WithMany(s => s.AmbulanceIncidents)
            .HasForeignKey(x => x.InstitutionServiceId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Ambulance_Incident_Institution_service");
    }
}

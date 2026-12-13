using GovBalance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GovBalance.Infrastructure.Persistence.Configurations;

public class InstitutionTypeConfiguration : IEntityTypeConfiguration<InstitutionType>
{
    public void Configure(EntityTypeBuilder<InstitutionType> builder)
    {
        builder.ToTable("Institution_Type", "dbo");
        builder.HasKey(x => x.InstitutionTypeId);

        builder.Property(x => x.InstitutionTypeId)
            .HasColumnName("Ins_T_ID")
            .UseIdentityColumn();

        builder.Property(x => x.TypeName)
            .HasColumnName("Ins_T_Name")
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(x => x.TypeName)
            .IsUnique()
            .HasDatabaseName("UQ_Institution_Type_Ins_T_Name");
    }
}

public class InstitutionConfiguration : IEntityTypeConfiguration<Institution>
{
    public void Configure(EntityTypeBuilder<Institution> builder)
    {
        builder.ToTable("Institution", "dbo");
        builder.HasKey(x => x.InstitutionId);

        builder.Property(x => x.InstitutionId)
            .HasColumnName("Ins_ID")
            .UseIdentityColumn();

        builder.Property(x => x.InstitutionName)
            .HasColumnName("Ins_Name")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.Address)
            .HasColumnName("Address")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(x => x.EstablishmentDate)
            .HasColumnName("Establishment_Date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.AreaId)
            .HasColumnName("Area_ID")
            .IsRequired();

        builder.Property(x => x.InstitutionTypeId)
            .HasColumnName("InstitutionTypeID")
            .IsRequired();

        builder.HasIndex(x => x.AreaId).HasDatabaseName("IX_Institution_Area_ID");
        builder.HasIndex(x => x.InstitutionTypeId).HasDatabaseName("IX_Institution_InstitutionTypeID");
        builder.HasIndex(x => x.InstitutionName).HasDatabaseName("IX_Institution_Ins_Name");

        builder.HasOne(x => x.Area)
            .WithMany(a => a.Institutions)
            .HasForeignKey(x => x.AreaId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Institution_Area");

        builder.HasOne(x => x.InstitutionType)
            .WithMany(t => t.Institutions)
            .HasForeignKey(x => x.InstitutionTypeId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Institution_InstitutionType");
    }
}

public class ServiceTypeConfiguration : IEntityTypeConfiguration<ServiceType>
{
    public void Configure(EntityTypeBuilder<ServiceType> builder)
    {
        builder.ToTable("Service_Type", "dbo");
        builder.HasKey(x => x.ServiceTypeId);

        builder.Property(x => x.ServiceTypeId)
            .HasColumnName("Service_Type_ID")
            .UseIdentityColumn();

        builder.Property(x => x.ServiceName)
            .HasColumnName("Service_Name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.ServiceCategory)
            .HasColumnName("Service_Category")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasColumnName("Description")
            .HasMaxLength(1000);

        builder.HasIndex(x => x.ServiceName)
            .IsUnique()
            .HasDatabaseName("UQ_Service_Type_Service_Name");
    }
}

public class InstitutionServiceConfiguration : IEntityTypeConfiguration<InstitutionService>
{
    public void Configure(EntityTypeBuilder<InstitutionService> builder)
    {
        builder.ToTable("Institution_service", "dbo");
        builder.HasKey(x => x.InstitutionServiceId);

        builder.Property(x => x.InstitutionServiceId)
            .HasColumnName("Ins_S_ID")
            .UseIdentityColumn();

        builder.Property(x => x.InstitutionId)
            .HasColumnName("Ins_ID")
            .IsRequired();

        builder.Property(x => x.ServiceTypeId)
            .HasColumnName("ServiceTypeID")
            .IsRequired();

        builder.HasIndex(x => new { x.InstitutionId, x.ServiceTypeId })
            .IsUnique()
            .HasDatabaseName("UQ_Institution_service_Ins_Service");

        builder.HasIndex(x => x.ServiceTypeId)
            .HasDatabaseName("IX_Institution_service_ServiceTypeID");

        builder.HasOne(x => x.Institution)
            .WithMany(i => i.InstitutionServices)
            .HasForeignKey(x => x.InstitutionId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_Institution_service_Institution");

        builder.HasOne(x => x.ServiceType)
            .WithMany(s => s.InstitutionServices)
            .HasForeignKey(x => x.ServiceTypeId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Institution_service_ServiceType");
    }
}

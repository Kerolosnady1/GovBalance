using GovBalance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GovBalance.Infrastructure.Persistence.Configurations;

public class GovernorateConfiguration : IEntityTypeConfiguration<Governorate>
{
    public void Configure(EntityTypeBuilder<Governorate> builder)
    {
        builder.ToTable("Governorate", "dbo");
        builder.HasKey(x => x.GovernorateId);

        builder.Property(x => x.GovernorateId)
            .HasColumnName("G_id")
            .UseIdentityColumn();

        builder.Property(x => x.GovernorateName)
            .HasColumnName("G_Name")
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(x => x.GovernorateName)
            .IsUnique()
            .HasDatabaseName("UQ_Governorate_G_Name");
    }
}

public class GovernoratePopulationConfiguration : IEntityTypeConfiguration<GovernoratePopulation>
{
    public void Configure(EntityTypeBuilder<GovernoratePopulation> builder)
    {
        builder.ToTable("Governorate_Population", "dbo", t =>
        {
            t.HasCheckConstraint("CK_Governorate_Population_Count", "[Population_Count] >= 0");
            t.HasCheckConstraint("CK_Governorate_Population_Year", "[Population_Year] BETWEEN 1900 AND 2100");
        });

        builder.HasKey(x => new { x.GovernorateId, x.PopulationYear });

        builder.Property(x => x.GovernorateId)
            .HasColumnName("G_id")
            .IsRequired();

        builder.Property(x => x.PopulationYear)
            .HasColumnName("Population_Year")
            .IsRequired();

        builder.Property(x => x.PopulationCount)
            .HasColumnName("Population_Count")
            .IsRequired();

        builder.HasOne(x => x.Governorate)
            .WithMany(g => g.Populations)
            .HasForeignKey(x => x.GovernorateId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_Governorate_Population_Governorate");
    }
}

public class AreaConfiguration : IEntityTypeConfiguration<Area>
{
    public void Configure(EntityTypeBuilder<Area> builder)
    {
        builder.ToTable("Area", "dbo");
        builder.HasKey(x => x.AreaId);

        builder.Property(x => x.AreaId)
            .HasColumnName("Area_ID")
            .UseIdentityColumn();

        builder.Property(x => x.AreaName)
            .HasColumnName("A_Name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.GovernorateId)
            .HasColumnName("G_id")
            .IsRequired();

        builder.HasIndex(x => new { x.GovernorateId, x.AreaName })
            .IsUnique()
            .HasDatabaseName("UQ_Area_Governorate_Name");

        builder.HasIndex(x => x.GovernorateId)
            .HasDatabaseName("IX_Area_G_id");

        builder.HasOne(x => x.Governorate)
            .WithMany(g => g.Areas)
            .HasForeignKey(x => x.GovernorateId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Area_Governorate");
    }
}

using GovBalance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GovBalance.Infrastructure.Persistence.Configurations;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("Student", "dbo");
        builder.HasKey(x => x.StudentId);

        builder.Property(x => x.StudentId)
            .HasColumnName("Student_ID")
            .UseIdentityColumn();

        builder.Property(x => x.StudentCode)
            .HasColumnName("Student_Code")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.StudentName)
            .HasColumnName("Student_Name")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.InstitutionId)
            .HasColumnName("Ins_ID")
            .IsRequired();

        builder.HasIndex(x => new { x.InstitutionId, x.StudentCode })
            .IsUnique()
            .HasDatabaseName("UQ_Student_Ins_Code");

        builder.HasOne(x => x.Institution)
            .WithMany(i => i.Students)
            .HasForeignKey(x => x.InstitutionId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_Student_Institution");
    }
}

public class AcademicYearConfiguration : IEntityTypeConfiguration<AcademicYear>
{
    public void Configure(EntityTypeBuilder<AcademicYear> builder)
    {
        builder.ToTable("Academic_Year", "dbo", t =>
        {
            t.HasCheckConstraint("CK_Academic_Year_Dates", "[EndDate] > [StartDate]");
        });

        builder.HasKey(x => x.AcademicYearId);

        builder.Property(x => x.AcademicYearId)
            .HasColumnName("A_Year_ID")
            .UseIdentityColumn();

        builder.Property(x => x.YearName)
            .HasColumnName("Year_Name")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.StartDate)
            .HasColumnName("StartDate")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.EndDate)
            .HasColumnName("EndDate")
            .HasColumnType("date")
            .IsRequired();

        builder.HasIndex(x => x.YearName)
            .IsUnique()
            .HasDatabaseName("UQ_Academic_Year_Name");
    }
}

public class StudentResultConfiguration : IEntityTypeConfiguration<StudentResult>
{
    public void Configure(EntityTypeBuilder<StudentResult> builder)
    {
        builder.ToTable("Student_Result", "dbo", t =>
        {
            t.HasCheckConstraint("CK_Student_Result_Score", "[Total_Score] >= 0");
            t.HasCheckConstraint("CK_Student_Result_Status", "[ResultStatus] IN ('Pass', 'Fail')");
        });

        builder.HasKey(x => x.StudentResultId);

        builder.Property(x => x.StudentResultId)
            .HasColumnName("S_R_ID")
            .UseIdentityColumn();

        builder.Property(x => x.TotalScore)
            .HasColumnName("Total_Score")
            .HasColumnType("decimal(7,2)")
            .IsRequired();

        builder.Property(x => x.ResultStatus)
            .HasColumnName("ResultStatus")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.StudentId)
            .HasColumnName("Student_ID")
            .IsRequired();

        builder.Property(x => x.AcademicYearId)
            .HasColumnName("Academic_Year_ID")
            .IsRequired();

        builder.HasIndex(x => new { x.StudentId, x.AcademicYearId })
            .IsUnique()
            .HasDatabaseName("UQ_Student_Result_Student_Year");

        builder.HasIndex(x => x.AcademicYearId).HasDatabaseName("IX_Student_Result_Academic_Year_ID");
        builder.HasIndex(x => x.ResultStatus).HasDatabaseName("IX_Student_Result_ResultStatus");

        builder.HasOne(x => x.Student)
            .WithMany(s => s.StudentResults)
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_Student_Result_Student");

        builder.HasOne(x => x.AcademicYear)
            .WithMany(y => y.StudentResults)
            .HasForeignKey(x => x.AcademicYearId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Student_Result_Academic_Year");
    }
}

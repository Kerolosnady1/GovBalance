using GovBalance.Domain.Entities;
using GovBalance.Infrastructure.Identity;
using GovBalance.Infrastructure.Persistence.Infra;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GovBalance.Infrastructure.Persistence;

public class GovBalanceDbContext(DbContextOptions<GovBalanceDbContext> options)
    : IdentityDbContext<AppUser, AppRole, int>(options)
{
    // 18 Approved GovBalance Domain Entities (dbo schema)
    public DbSet<Governorate> Governorates => Set<Governorate>();
    public DbSet<GovernoratePopulation> GovernoratePopulations => Set<GovernoratePopulation>();
    public DbSet<Area> Areas => Set<Area>();
    public DbSet<InstitutionType> InstitutionTypes => Set<InstitutionType>();
    public DbSet<Institution> Institutions => Set<Institution>();
    public DbSet<ServiceType> ServiceTypes => Set<ServiceType>();
    public DbSet<InstitutionService> InstitutionServices => Set<InstitutionService>();
    public DbSet<ReportingPeriod> ReportingPeriods => Set<ReportingPeriod>();
    public DbSet<SurgeryType> SurgeryTypes => Set<SurgeryType>();
    public DbSet<SurgeryOutcome> SurgeryOutcomes => Set<SurgeryOutcome>();
    public DbSet<Surgery> Surgeries => Set<Surgery>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<AcademicYear> AcademicYears => Set<AcademicYear>();
    public DbSet<StudentResult> StudentResults => Set<StudentResult>();
    public DbSet<PoliceReport> PoliceReports => Set<PoliceReport>();
    public DbSet<AmbulanceIncident> AmbulanceIncidents => Set<AmbulanceIncident>();
    public DbSet<PerformanceMetric> PerformanceMetrics => Set<PerformanceMetric>();
    public DbSet<StatisticalRecord> StatisticalRecords => Set<StatisticalRecord>();

    // Framework Infrastructure Tables (infra schema - NOT domain entities)
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<SystemSetting> SystemSettings => Set<SystemSetting>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(GovBalanceDbContext).Assembly);

        builder.Entity<IdentityUserRole<int>>().ToTable("UserRoles", "infra");
        builder.Entity<IdentityUserClaim<int>>().ToTable("UserClaims", "infra");
        builder.Entity<IdentityUserLogin<int>>().ToTable("UserLogins", "infra");
        builder.Entity<IdentityRoleClaim<int>>().ToTable("RoleClaims", "infra");
        builder.Entity<IdentityUserToken<int>>().ToTable("UserTokens", "infra");
    }
}

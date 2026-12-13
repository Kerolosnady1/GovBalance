using GovBalance.Application.Interfaces;
using GovBalance.Infrastructure.Identity;
using GovBalance.Infrastructure.Persistence;
using GovBalance.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GovBalance.Infrastructure;

public static class InfrastructureRegistration
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Server=np:localhost;Database=GovBalance;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True";

        services.AddDbContext<GovBalanceDbContext>(options =>
            options.UseSqlServer(connectionString, b =>
            {
                b.MigrationsAssembly(typeof(GovBalanceDbContext).Assembly.FullName);
                b.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
            }));

        services.AddIdentity<AppUser, AppRole>(options =>
        {
            options.Password.RequireDigit = false;
            options.Password.RequireLowercase = false;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireUppercase = false;
            options.Password.RequiredLength = 6;
        })
        .AddEntityFrameworkStores<GovBalanceDbContext>()
        .AddDefaultTokenProviders();

        // Register domain/app services
        services.AddScoped<IScopeAuthorizationService, ScopeAuthorizationService>();
        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<IGradingConfigurationService, GradingConfigurationService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IGeographyService, GeographyService>();
        services.AddScoped<IInstitutionService, InstitutionService>();
        services.AddScoped<IHealthcareService, HealthcareService>();
        services.AddScoped<IEducationService, EducationService>();
        services.AddScoped<IPoliceService, PoliceService>();
        services.AddScoped<IAmbulanceService, AmbulanceService>();
        services.AddScoped<IStatisticsService, StatisticsService>();
        services.AddScoped<IDashboardAndComparisonService, DashboardAndComparisonService>();
        services.AddScoped<IReportExportService, ReportExportService>();

        return services;
    }
}

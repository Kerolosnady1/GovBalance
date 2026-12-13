using GovBalance.Application.Common;
using GovBalance.Application.DTOs.Ambulance;
using GovBalance.Application.DTOs.Auth;
using GovBalance.Application.DTOs.Dashboard;
using GovBalance.Application.DTOs.Education;
using GovBalance.Application.DTOs.Geography;
using GovBalance.Application.DTOs.Healthcare;
using GovBalance.Application.DTOs.Institutions;
using GovBalance.Application.DTOs.Police;
using GovBalance.Application.DTOs.Statistics;

namespace GovBalance.Application.Interfaces;

public interface ICurrentUserService
{
    int? UserId { get; }
    string? Email { get; }
    string? Role { get; }
    int? AssignedGovernorateId { get; }
    int? AssignedInstitutionId { get; }
    string? IpAddress { get; }
    bool IsAuthenticated { get; }
}

public interface IScopeAuthorizationService
{
    bool IsNationalScope();
    void EnsureCanReadGovernorate(int governorateId);
    void EnsureCanManageGovernorate(int governorateId);
    void EnsureCanManageInstitution(int institutionId, int governorateId);
    void EnsureCanWriteOperationalRecord(int institutionId, int governorateId);
    int? GetScopedGovernorateId();
    int? GetScopedInstitutionId();
}

public interface IAuditService
{
    Task LogAsync(
        string action,
        string entityName,
        string entityId,
        string summary,
        object? oldValues = null,
        object? newValues = null,
        CancellationToken cancellationToken = default);

    Task<PagedResult<AuditLogDto>> GetLogsAsync(PaginationQuery query, CancellationToken cancellationToken = default);
}

public interface IGradingConfigurationService
{
    Task<GradingConfigurationDto> GetConfigurationAsync(CancellationToken cancellationToken = default);
    Task<GradingConfigurationDto> UpdateConfigurationAsync(GradingConfigurationDto configuration, CancellationToken cancellationToken = default);
}

public interface IAuthService
{
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<AuthResponse> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default);
    Task LogoutAsync(string refreshToken, CancellationToken cancellationToken = default);
    Task<UserDto> GetCurrentUserAsync(CancellationToken cancellationToken = default);
    Task<PagedResult<UserDto>> GetUsersAsync(PaginationQuery query, CancellationToken cancellationToken = default);
    Task<UserDto> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default);
    Task<UserDto> UpdateUserAsync(int userId, UpdateUserRequest request, CancellationToken cancellationToken = default);
}

public interface IGeographyService
{
    Task<PagedResult<GovernorateDto>> GetGovernoratesAsync(PaginationQuery query, CancellationToken cancellationToken = default);
    Task<GovernorateDetailDto> GetGovernorateByIdAsync(int governorateId, CancellationToken cancellationToken = default);
    Task<GovernorateDto> CreateGovernorateAsync(CreateGovernorateRequest request, CancellationToken cancellationToken = default);
    Task<GovernorateDto> UpdateGovernorateAsync(int governorateId, UpdateGovernorateRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<GovernoratePopulationDto>> GetPopulationsAsync(int governorateId, CancellationToken cancellationToken = default);
    Task<GovernoratePopulationDto> UpsertPopulationAsync(UpsertGovernoratePopulationRequest request, CancellationToken cancellationToken = default);
    Task<PagedResult<AreaDto>> GetAreasAsync(PaginationQuery query, int? governorateId, CancellationToken cancellationToken = default);
    Task<AreaDto> CreateAreaAsync(CreateAreaRequest request, CancellationToken cancellationToken = default);
    Task<AreaDto> UpdateAreaAsync(int areaId, UpdateAreaRequest request, CancellationToken cancellationToken = default);
    Task DeleteAreaAsync(int areaId, CancellationToken cancellationToken = default);
}

public interface IInstitutionService
{
    Task<IReadOnlyList<InstitutionTypeDto>> GetInstitutionTypesAsync(CancellationToken cancellationToken = default);
    Task<InstitutionTypeDto> CreateInstitutionTypeAsync(CreateInstitutionTypeRequest request, CancellationToken cancellationToken = default);
    Task<PagedResult<InstitutionDto>> GetInstitutionsAsync(PaginationQuery query, int? governorateId, int? areaId, int? institutionTypeId, CancellationToken cancellationToken = default);
    Task<InstitutionDetailDto> GetInstitutionByIdAsync(int institutionId, CancellationToken cancellationToken = default);
    Task<InstitutionDto> CreateInstitutionAsync(CreateInstitutionRequest request, CancellationToken cancellationToken = default);
    Task<InstitutionDto> UpdateInstitutionAsync(int institutionId, UpdateInstitutionRequest request, CancellationToken cancellationToken = default);
    Task DeleteInstitutionAsync(int institutionId, CancellationToken cancellationToken = default);

    Task<PagedResult<ServiceTypeDto>> GetServiceTypesAsync(PaginationQuery query, string? category, CancellationToken cancellationToken = default);
    Task<ServiceTypeDto> CreateServiceTypeAsync(CreateServiceTypeRequest request, CancellationToken cancellationToken = default);
    Task<ServiceTypeDto> UpdateServiceTypeAsync(int serviceTypeId, UpdateServiceTypeRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<InstitutionServiceDto>> GetInstitutionServicesAsync(int? institutionId, int? governorateId, string? category, CancellationToken cancellationToken = default);
    Task<InstitutionServiceDto> AssignServiceAsync(AssignServiceRequest request, CancellationToken cancellationToken = default);
    Task RemoveInstitutionServiceAsync(int institutionServiceId, CancellationToken cancellationToken = default);
}

public interface IHealthcareService
{
    Task<IReadOnlyList<SurgeryTypeDto>> GetSurgeryTypesAsync(CancellationToken cancellationToken = default);
    Task<SurgeryTypeDto> CreateSurgeryTypeAsync(CreateSurgeryTypeRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SurgeryOutcomeDto>> GetSurgeryOutcomesAsync(CancellationToken cancellationToken = default);
    Task<SurgeryOutcomeDto> CreateSurgeryOutcomeAsync(CreateSurgeryOutcomeRequest request, CancellationToken cancellationToken = default);
    Task<PagedResult<SurgeryDto>> GetSurgeriesAsync(SurgeryFilterQuery query, CancellationToken cancellationToken = default);
    Task<SurgeryDto> CreateSurgeryAsync(CreateSurgeryRequest request, CancellationToken cancellationToken = default);
    Task<SurgeryDto> UpdateSurgeryAsync(int surgeryId, UpdateSurgeryRequest request, CancellationToken cancellationToken = default);
    Task DeleteSurgeryAsync(int surgeryId, CancellationToken cancellationToken = default);
    Task<HealthcareAnalyticsDto> GetAnalyticsAsync(SurgeryFilterQuery query, CancellationToken cancellationToken = default);
}

public interface IEducationService
{
    Task<IReadOnlyList<AcademicYearDto>> GetAcademicYearsAsync(CancellationToken cancellationToken = default);
    Task<AcademicYearDto> CreateAcademicYearAsync(CreateAcademicYearRequest request, CancellationToken cancellationToken = default);
    Task<AcademicYearDto> UpdateAcademicYearAsync(int academicYearId, UpdateAcademicYearRequest request, CancellationToken cancellationToken = default);
    Task<PagedResult<StudentDto>> GetStudentsAsync(EducationFilterQuery query, CancellationToken cancellationToken = default);
    Task<StudentDto> CreateStudentAsync(CreateStudentRequest request, CancellationToken cancellationToken = default);
    Task<StudentDto> UpdateStudentAsync(int studentId, UpdateStudentRequest request, CancellationToken cancellationToken = default);
    Task DeleteStudentAsync(int studentId, CancellationToken cancellationToken = default);
    Task<PagedResult<StudentResultDto>> GetStudentResultsAsync(EducationFilterQuery query, CancellationToken cancellationToken = default);
    Task<StudentResultDto> CreateStudentResultAsync(CreateStudentResultRequest request, CancellationToken cancellationToken = default);
    Task<StudentResultDto> UpdateStudentResultAsync(int studentResultId, UpdateStudentResultRequest request, CancellationToken cancellationToken = default);
    Task DeleteStudentResultAsync(int studentResultId, CancellationToken cancellationToken = default);
    Task<EducationAnalyticsDto> GetAnalyticsAsync(EducationFilterQuery query, CancellationToken cancellationToken = default);
}

public interface IPoliceService
{
    Task<PagedResult<PoliceReportDto>> GetReportsAsync(PoliceFilterQuery query, CancellationToken cancellationToken = default);
    Task<PoliceReportDto> CreateReportAsync(CreatePoliceReportRequest request, CancellationToken cancellationToken = default);
    Task<PoliceReportDto> UpdateReportAsync(int reportId, UpdatePoliceReportRequest request, CancellationToken cancellationToken = default);
    Task DeleteReportAsync(int reportId, CancellationToken cancellationToken = default);
    Task<PoliceAnalyticsDto> GetAnalyticsAsync(PoliceFilterQuery query, CancellationToken cancellationToken = default);
}

public interface IAmbulanceService
{
    Task<PagedResult<AmbulanceIncidentDto>> GetIncidentsAsync(AmbulanceFilterQuery query, CancellationToken cancellationToken = default);
    Task<AmbulanceIncidentDto> CreateIncidentAsync(CreateAmbulanceIncidentRequest request, CancellationToken cancellationToken = default);
    Task<AmbulanceIncidentDto> UpdateIncidentAsync(int incidentId, UpdateAmbulanceIncidentRequest request, CancellationToken cancellationToken = default);
    Task DeleteIncidentAsync(int incidentId, CancellationToken cancellationToken = default);
    Task<AmbulanceAnalyticsDto> GetAnalyticsAsync(AmbulanceFilterQuery query, CancellationToken cancellationToken = default);
}

public interface IStatisticsService
{
    Task<IReadOnlyList<PerformanceMetricDto>> GetMetricsAsync(CancellationToken cancellationToken = default);
    Task<PerformanceMetricDto> CreateMetricAsync(CreatePerformanceMetricRequest request, CancellationToken cancellationToken = default);
    Task<PerformanceMetricDto> UpdateMetricAsync(int metricId, UpdatePerformanceMetricRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ReportingPeriodDto>> GetReportingPeriodsAsync(CancellationToken cancellationToken = default);
    Task<ReportingPeriodDto> CreateReportingPeriodAsync(CreateReportingPeriodRequest request, CancellationToken cancellationToken = default);
    Task<ReportingPeriodDto> UpdateReportingPeriodAsync(int periodId, UpdateReportingPeriodRequest request, CancellationToken cancellationToken = default);
    Task<PagedResult<StatisticalRecordDto>> GetStatisticalRecordsAsync(StatisticalRecordFilterQuery query, CancellationToken cancellationToken = default);
    Task<StatisticalRecordDto> CreateStatisticalRecordAsync(CreateStatisticalRecordRequest request, CancellationToken cancellationToken = default);
    Task<StatisticalRecordDto> UpdateStatisticalRecordAsync(int recordId, UpdateStatisticalRecordRequest request, CancellationToken cancellationToken = default);
    Task DeleteStatisticalRecordAsync(int recordId, CancellationToken cancellationToken = default);
}

public interface IDashboardAndComparisonService
{
    Task<NationalDashboardDto> GetNationalDashboardAsync(DateOnly? startDate, DateOnly? endDate, int? populationYear, CancellationToken cancellationToken = default);
    Task<GovernorateComparisonReportDto> CompareGovernoratesAsync(GovernorateComparisonQuery query, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<InstitutionComparisonItemDto>> CompareInstitutionsAsync(InstitutionComparisonQuery query, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PeriodComparisonItemDto>> ComparePeriodsAsync(int? governorateId, CancellationToken cancellationToken = default);
}

public record ExportedFileResult(byte[] Content, string ContentType, string FileName);

public interface IReportExportService
{
    Task<ExportedFileResult> ExportAsync(ReportExportQuery query, CancellationToken cancellationToken = default);
}

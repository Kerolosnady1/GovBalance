namespace GovBalance.Application.DTOs.Dashboard;

public record InstitutionTypeBreakdownDto(string Sector, int Count);

public record ServiceAvailabilityIndicatorDto(
    string ServiceCategory,
    int DistinctServices,
    int InstitutionAssignments,
    int GovernoratesCovered,
    int TotalGovernorates,
    decimal CoveragePercentage);

public record GovernorateOverviewRowDto(
    int GovernorateId,
    string GovernorateName,
    int? PopulationYear,
    int? PopulationCount,
    int TotalInstitutions,
    int HospitalsCount,
    int SchoolsCount,
    int PoliceStationsCount,
    int AmbulanceCentersCount,
    int TotalAssignedServices,
    decimal? InstitutionsPer100k,
    decimal? HospitalsPer100k,
    decimal? SchoolsPer100k,
    decimal? SurgicalSuccessRate,
    decimal? EducationPassRate,
    decimal? PoliceResolutionRate,
    decimal? AvgAmbulanceResponseMinutes);

public record NationalTrendPointDto(
    string PeriodLabel,
    decimal? SurgicalSuccessRate,
    decimal? EducationPassRate,
    decimal? PoliceResolutionRate,
    decimal? AvgAmbulanceResponseMinutes);

public record NationalDashboardDto(
    int TotalGovernorates,
    int TotalAreas,
    int TotalInstitutions,
    int TotalHospitals,
    int TotalSchools,
    int TotalPoliceStations,
    int TotalAmbulanceCenters,
    int TotalOtherInstitutions,
    int TotalServiceTypes,
    int TotalInstitutionServiceAssignments,
    long TotalCoveredPopulation,
    int? PopulationReferenceYear,
    decimal? NationalInstitutionsPer100k,
    int TotalSurgeries,
    int ClassifiedSurgeries,
    decimal? NationalSurgicalSuccessRate,
    decimal? NationalSurgicalFailureRate,
    int TotalStudentResults,
    decimal? NationalEducationPassRate,
    decimal? NationalEducationFailureRate,
    int TotalPoliceReports,
    decimal? NationalPoliceResolutionRate,
    int TotalAmbulanceIncidents,
    decimal? NationalAvgAmbulanceResponseMinutes,
    IReadOnlyList<InstitutionTypeBreakdownDto> InstitutionDistribution,
    IReadOnlyList<ServiceAvailabilityIndicatorDto> ServiceAvailability,
    IReadOnlyList<GovernorateOverviewRowDto> GovernorateSummaries,
    IReadOnlyList<NationalTrendPointDto> PerformanceTrends);

public class GovernorateComparisonQuery
{
    public List<int> GovernorateIds { get; set; } = [];
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public int? PopulationYear { get; set; }
    public int? AcademicYearId { get; set; }
    public int? PeriodId { get; set; }
}

public record MetricDefinitionNoteDto(
    string MetricKey,
    string MetricName,
    string FormulaOrDefinition,
    string ComparisonBasis,
    string Caveat);

public record GovernorateComparisonItemDto(
    int GovernorateId,
    string GovernorateName,
    int? PopulationYear,
    int? PopulationCount,
    bool HasPopulationData,
    int HospitalsCount,
    int SchoolsCount,
    int PoliceStationsCount,
    int AmbulanceCentersCount,
    int TotalInstitutions,
    int AvailableHealthcareServices,
    int AvailableEducationServices,
    int AvailableSecurityServices,
    int AvailableAmbulanceServices,
    decimal? HospitalsPer100k,
    decimal? SchoolsPer100k,
    decimal? PoliceStationsPer100k,
    decimal? AmbulanceCentersPer100k,
    int TotalSurgeries,
    int ClassifiedSurgeries,
    decimal? SurgeriesPerHospital,
    decimal? SurgicalSuccessRate,
    int TotalSchoolsEvaluated,
    int TotalStudents,
    decimal? StudentsPerSchool,
    decimal? EducationPassRate,
    int TotalPoliceReports,
    decimal? ReportsPer100k,
    decimal? PoliceResolutionRate,
    int TotalAmbulanceIncidents,
    decimal? IncidentsPer100k,
    decimal? AverageAmbulanceResponseMinutes,
    decimal? CompletedAmbulancePercentage,
    decimal DataCompletenessPercentage);

public record EqualityGapAlertDto(
    int GovernorateId,
    string GovernorateName,
    string Domain,
    string Indicator,
    decimal GovernorateValue,
    decimal NationalAverage,
    decimal GapPercentage,
    string Severity);

public record GovernorateComparisonReportDto(
    string TimePeriodLabel,
    int? PopulationYear,
    string ComparisonBasis,
    IReadOnlyList<MetricDefinitionNoteDto> MetricDefinitions,
    IReadOnlyList<GovernorateComparisonItemDto> Governorates,
    IReadOnlyList<EqualityGapAlertDto> IdentifiedGaps);

public class InstitutionComparisonQuery
{
    public int InstitutionTypeId { get; set; }
    public List<int> InstitutionIds { get; set; } = [];
    public int? GovernorateId { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public int? AcademicYearId { get; set; }
}

public record InstitutionComparisonItemDto(
    int InstitutionId,
    string InstitutionName,
    string InstitutionTypeName,
    string Sector,
    string GovernorateName,
    string AreaName,
    int ServicesCount,
    int PrimaryRecordCount,
    decimal? PrimaryRateOrAverage,
    string PrimaryMetricLabel,
    string PrimaryUnit);

public record PeriodComparisonItemDto(
    int PeriodId,
    string PeriodName,
    DateOnly StartDate,
    DateOnly EndDate,
    int RecordCount,
    decimal? AverageMetricValue,
    int SurgeriesCount,
    decimal? SurgicalSuccessRate,
    int PoliceReportsCount,
    decimal? PoliceResolutionRate,
    int AmbulanceIncidentsCount,
    decimal? AvgAmbulanceResponseMinutes);

public class ReportExportQuery
{
    public string ReportType { get; set; } = "governorate"; // governorate, institution, healthcare, education, police, ambulance, comparison
    public string Format { get; set; } = "pdf"; // pdf, xlsx, csv
    public int? GovernorateId { get; set; }
    public int? InstitutionTypeId { get; set; }
    public int? ServiceTypeId { get; set; }
    public int? AcademicYearId { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
}

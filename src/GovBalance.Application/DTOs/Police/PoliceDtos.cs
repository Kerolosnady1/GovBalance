namespace GovBalance.Application.DTOs.Police;

public record PoliceReportDto(
    int PoliceReportId,
    DateOnly ReportDate,
    string ReportCategory,
    string ReportStatus,
    int InstitutionServiceId,
    int InstitutionId,
    string PoliceStationName,
    int GovernorateId,
    string GovernorateName,
    int ServiceTypeId,
    string ServiceName);

public record CreatePoliceReportRequest(
    DateOnly ReportDate,
    string ReportCategory,
    string ReportStatus,
    int InstitutionServiceId);

public record UpdatePoliceReportRequest(
    DateOnly ReportDate,
    string ReportCategory,
    string ReportStatus,
    int InstitutionServiceId);

public class PoliceFilterQuery : Common.PaginationQuery
{
    public int? GovernorateId { get; set; }
    public int? InstitutionId { get; set; }
    public string? ReportCategory { get; set; }
    public string? ReportStatus { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
}

public record PoliceStationSummaryDto(
    int InstitutionId,
    string PoliceStationName,
    int GovernorateId,
    string GovernorateName,
    int TotalReports,
    int ResolvedReports,
    int UnderInvestigationReports,
    int UnresolvedReports,
    decimal? ResolutionPercentage);

public record GovernoratePoliceSummaryDto(
    int GovernorateId,
    string GovernorateName,
    int PoliceStationCount,
    int TotalReports,
    int ResolvedReports,
    int UnderInvestigationReports,
    int UnresolvedReports,
    decimal? ResolutionPercentage);

public record ReportCategoryDistributionDto(
    string ReportCategory,
    int Count,
    int ResolvedCount,
    int UnderInvestigationCount,
    int UnresolvedCount);

public record PoliceTrendPointDto(
    string PeriodLabel,
    int TotalReports,
    int ResolvedReports,
    int UnderInvestigationReports,
    int UnresolvedReports,
    decimal? ResolutionPercentage);

public record PoliceAnalyticsDto(
    int TotalReports,
    int ResolvedReports,
    int UnderInvestigationReports,
    int UnresolvedReports,
    decimal? ResolutionPercentage,
    IReadOnlyList<ReportCategoryDistributionDto> ByCategory,
    IReadOnlyList<PoliceStationSummaryDto> ByStation,
    IReadOnlyList<GovernoratePoliceSummaryDto> ByGovernorate,
    IReadOnlyList<PoliceTrendPointDto> Trends);

namespace GovBalance.Application.DTOs.Statistics;

/// <summary>
/// Maps Performance_Metric.Performance physical column to Description consistently in API DTOs.
/// </summary>
public record PerformanceMetricDto(
    int MetricId,
    string MetricName,
    string? Description,
    string UnitOfMeasure,
    int RecordCount);

public record CreatePerformanceMetricRequest(
    string MetricName,
    string? Description,
    string UnitOfMeasure);

public record UpdatePerformanceMetricRequest(
    string MetricName,
    string? Description,
    string UnitOfMeasure);

public record ReportingPeriodDto(
    int PeriodId,
    string PeriodName,
    DateOnly StartDate,
    DateOnly EndDate,
    int RecordCount);

public record CreateReportingPeriodRequest(
    string PeriodName,
    DateOnly StartDate,
    DateOnly EndDate);

public record UpdateReportingPeriodRequest(
    string PeriodName,
    DateOnly StartDate,
    DateOnly EndDate);

public record StatisticalRecordDto(
    int RecordId,
    decimal MetricValue,
    int InstitutionServiceId,
    int InstitutionId,
    string InstitutionName,
    int GovernorateId,
    string GovernorateName,
    int ServiceTypeId,
    string ServiceName,
    int MetricId,
    string MetricName,
    string UnitOfMeasure,
    int PeriodId,
    string PeriodName,
    DateOnly PeriodStartDate,
    DateOnly PeriodEndDate);

public record CreateStatisticalRecordRequest(
    int InstitutionServiceId,
    int MetricId,
    int PeriodId,
    decimal MetricValue);

public record UpdateStatisticalRecordRequest(
    int InstitutionServiceId,
    int MetricId,
    int PeriodId,
    decimal MetricValue);

public class StatisticalRecordFilterQuery : Common.PaginationQuery
{
    public int? GovernorateId { get; set; }
    public int? InstitutionId { get; set; }
    public int? ServiceTypeId { get; set; }
    public int? MetricId { get; set; }
    public int? PeriodId { get; set; }
}

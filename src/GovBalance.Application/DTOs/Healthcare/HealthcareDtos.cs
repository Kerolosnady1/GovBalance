namespace GovBalance.Application.DTOs.Healthcare;

public record SurgeryTypeDto(int SurgeryTypeId, string SurgeryTypeName, int SurgeryCount);
public record CreateSurgeryTypeRequest(string SurgeryTypeName);
public record UpdateSurgeryTypeRequest(string SurgeryTypeName);

public record SurgeryOutcomeDto(int OutcomeId, string OutcomeName, string? Description, bool IsClassified);
public record CreateSurgeryOutcomeRequest(string OutcomeName, string? Description);
public record UpdateSurgeryOutcomeRequest(string OutcomeName, string? Description);

public record SurgeryDto(
    int SurgeryId,
    DateOnly SurgeryDate,
    int InstitutionServiceId,
    int InstitutionId,
    string InstitutionName,
    int GovernorateId,
    string GovernorateName,
    int ServiceTypeId,
    string ServiceName,
    int SurgeryTypeId,
    string SurgeryTypeName,
    int OutcomeId,
    string OutcomeName,
    bool IsClassifiedOutcome);

public record CreateSurgeryRequest(
    DateOnly SurgeryDate,
    int InstitutionServiceId,
    int SurgeryTypeId,
    int OutcomeId);

public record UpdateSurgeryRequest(
    DateOnly SurgeryDate,
    int InstitutionServiceId,
    int SurgeryTypeId,
    int OutcomeId);

public class SurgeryFilterQuery : Common.PaginationQuery
{
    public int? GovernorateId { get; set; }
    public int? InstitutionId { get; set; }
    public int? SurgeryTypeId { get; set; }
    public int? OutcomeId { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
}

public record HospitalSurgerySummaryDto(
    int InstitutionId,
    string HospitalName,
    int GovernorateId,
    string GovernorateName,
    int TotalSurgeries,
    int SuccessfulSurgeries,
    int UnsuccessfulSurgeries,
    int UnknownOrOtherOutcomes,
    int ClassifiedSurgeries,
    decimal? SuccessRate,
    decimal? FailureRate);

public record GovernorateSurgerySummaryDto(
    int GovernorateId,
    string GovernorateName,
    int HospitalCount,
    int TotalSurgeries,
    int SuccessfulSurgeries,
    int UnsuccessfulSurgeries,
    int UnknownOrOtherOutcomes,
    int ClassifiedSurgeries,
    decimal? SuccessRate,
    decimal? FailureRate);

public record SurgeryTypeDistributionDto(
    int SurgeryTypeId,
    string SurgeryTypeName,
    int Count,
    int SuccessfulCount,
    int UnsuccessfulCount,
    decimal? SuccessRate);

public record SurgeryTrendPointDto(
    string PeriodLabel,
    int TotalSurgeries,
    int SuccessfulSurgeries,
    int UnsuccessfulSurgeries,
    int UnknownOrOtherOutcomes,
    decimal? SuccessRate);

public record HealthcareAnalyticsDto(
    int TotalSurgeries,
    int SuccessfulSurgeries,
    int UnsuccessfulSurgeries,
    int UnknownOrOtherOutcomes,
    int ClassifiedSurgeries,
    decimal? SuccessRate,
    decimal? FailureRate,
    IReadOnlyList<HospitalSurgerySummaryDto> ByHospital,
    IReadOnlyList<GovernorateSurgerySummaryDto> ByGovernorate,
    IReadOnlyList<SurgeryTypeDistributionDto> BySurgeryType,
    IReadOnlyList<SurgeryTrendPointDto> Trends);

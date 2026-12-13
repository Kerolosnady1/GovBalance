namespace GovBalance.Application.DTOs.Ambulance;

public record AmbulanceIncidentDto(
    int IncidentId,
    DateOnly IncidentDate,
    string IncidentType,
    decimal? ResponseTimeMinutes,
    string IncidentStatus,
    int InstitutionServiceId,
    int InstitutionId,
    string AmbulanceCenterName,
    int GovernorateId,
    string GovernorateName,
    int ServiceTypeId,
    string ServiceName);

public record CreateAmbulanceIncidentRequest(
    DateOnly IncidentDate,
    string IncidentType,
    decimal? ResponseTimeMinutes,
    string IncidentStatus,
    int InstitutionServiceId);

public record UpdateAmbulanceIncidentRequest(
    DateOnly IncidentDate,
    string IncidentType,
    decimal? ResponseTimeMinutes,
    string IncidentStatus,
    int InstitutionServiceId);

public class AmbulanceFilterQuery : Common.PaginationQuery
{
    public int? GovernorateId { get; set; }
    public int? InstitutionId { get; set; }
    public string? IncidentType { get; set; }
    public string? IncidentStatus { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
}

public record AmbulanceCenterSummaryDto(
    int InstitutionId,
    string CenterName,
    int GovernorateId,
    string GovernorateName,
    int TotalIncidents,
    int CompletedIncidents,
    int CancelledIncidents,
    int UnableToRespondIncidents,
    int ValidResponseCount,
    decimal? AverageResponseTimeMinutes,
    decimal? MinResponseTimeMinutes,
    decimal? MaxResponseTimeMinutes,
    decimal? CompletedPercentage);

public record GovernorateAmbulanceSummaryDto(
    int GovernorateId,
    string GovernorateName,
    int CenterCount,
    int TotalIncidents,
    int CompletedIncidents,
    int CancelledIncidents,
    int UnableToRespondIncidents,
    int ValidResponseCount,
    decimal? AverageResponseTimeMinutes,
    decimal? MinResponseTimeMinutes,
    decimal? MaxResponseTimeMinutes,
    decimal? CompletedPercentage);

public record AmbulanceTrendPointDto(
    string PeriodLabel,
    int TotalIncidents,
    int CompletedIncidents,
    int CancelledIncidents,
    int UnableToRespondIncidents,
    decimal? AverageResponseTimeMinutes);

public record IncidentTypeDistributionDto(
    string IncidentType,
    int Count,
    int CompletedCount,
    decimal? AverageResponseTimeMinutes);

public record AmbulanceAnalyticsDto(
    int TotalIncidents,
    int CompletedIncidents,
    int CancelledIncidents,
    int UnableToRespondIncidents,
    int ValidResponseTimeCount,
    decimal? AverageResponseTimeMinutes,
    decimal? MinResponseTimeMinutes,
    decimal? MaxResponseTimeMinutes,
    decimal? CompletedPercentage,
    IReadOnlyList<IncidentTypeDistributionDto> ByIncidentType,
    IReadOnlyList<AmbulanceCenterSummaryDto> ByCenter,
    IReadOnlyList<GovernorateAmbulanceSummaryDto> ByGovernorate,
    IReadOnlyList<AmbulanceTrendPointDto> Trends);

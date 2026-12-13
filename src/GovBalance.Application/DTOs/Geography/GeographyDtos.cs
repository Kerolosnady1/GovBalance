namespace GovBalance.Application.DTOs.Geography;

public record GovernorateDto(
    int GovernorateId,
    string GovernorateName,
    int AreaCount,
    int InstitutionCount,
    int? LatestPopulationYear,
    int? LatestPopulationCount);

public record GovernoratePopulationDto(
    int GovernorateId,
    string GovernorateName,
    int PopulationYear,
    int PopulationCount);

public record GovernorateTypeCountDto(
    int InstitutionTypeId,
    string TypeName,
    int Count);

public record GovernorateServiceAvailabilityDto(
    int ServiceTypeId,
    string ServiceName,
    string ServiceCategory,
    int InstitutionCount);

public record GovernorateDetailDto(
    int GovernorateId,
    string GovernorateName,
    int? LatestPopulationYear,
    int? LatestPopulationCount,
    IReadOnlyList<GovernoratePopulationDto> PopulationHistory,
    IReadOnlyList<AreaDto> Areas,
    IReadOnlyList<GovernorateTypeCountDto> InstitutionsByType,
    IReadOnlyList<GovernorateServiceAvailabilityDto> ServiceAvailability,
    int TotalInstitutions,
    int TotalServices,
    decimal? InstitutionsPer100k,
    decimal? SurgicalSuccessRate,
    decimal? EducationPassRate,
    decimal? PoliceResolutionRate,
    decimal? AverageAmbulanceResponseMinutes);

public record CreateGovernorateRequest(string GovernorateName);
public record UpdateGovernorateRequest(string GovernorateName);

public record UpsertGovernoratePopulationRequest(int GovernorateId, int PopulationYear, int PopulationCount);

public record AreaDto(
    int AreaId,
    string AreaName,
    int GovernorateId,
    string GovernorateName,
    int InstitutionCount);

public record CreateAreaRequest(string AreaName, int GovernorateId);
public record UpdateAreaRequest(string AreaName, int GovernorateId);

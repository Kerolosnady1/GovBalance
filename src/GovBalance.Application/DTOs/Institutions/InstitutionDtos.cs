namespace GovBalance.Application.DTOs.Institutions;

public record InstitutionTypeDto(
    int InstitutionTypeId,
    string TypeName,
    string Sector,
    int InstitutionCount);

public record CreateInstitutionTypeRequest(string TypeName);
public record UpdateInstitutionTypeRequest(string TypeName);

public record ServiceTypeDto(
    int ServiceTypeId,
    string ServiceName,
    string ServiceCategory,
    string? Description,
    int AssignedInstitutionCount);

public record CreateServiceTypeRequest(string ServiceName, string ServiceCategory, string? Description);
public record UpdateServiceTypeRequest(string ServiceName, string ServiceCategory, string? Description);

public record InstitutionServiceDto(
    int InstitutionServiceId,
    int InstitutionId,
    string InstitutionName,
    int ServiceTypeId,
    string ServiceName,
    string ServiceCategory,
    string? Description);

public record AssignServiceRequest(int InstitutionId, int ServiceTypeId);

public record InstitutionDto(
    int InstitutionId,
    string InstitutionName,
    string Address,
    DateOnly EstablishmentDate,
    int AreaId,
    string AreaName,
    int GovernorateId,
    string GovernorateName,
    int InstitutionTypeId,
    string InstitutionTypeName,
    string Sector,
    int ServiceCount);

public record InstitutionDetailDto(
    int InstitutionId,
    string InstitutionName,
    string Address,
    DateOnly EstablishmentDate,
    int AreaId,
    string AreaName,
    int GovernorateId,
    string GovernorateName,
    int InstitutionTypeId,
    string InstitutionTypeName,
    string Sector,
    IReadOnlyList<InstitutionServiceDto> Services,
    int TotalSurgeries,
    decimal? SurgicalSuccessRate,
    int TotalStudents,
    decimal? EducationPassRate,
    int TotalPoliceReports,
    decimal? PoliceResolutionRate,
    int TotalAmbulanceIncidents,
    decimal? AvgAmbulanceResponseMinutes,
    int TotalStatisticalRecords);

public record CreateInstitutionRequest(
    string InstitutionName,
    string Address,
    DateOnly EstablishmentDate,
    int AreaId,
    int InstitutionTypeId);

public record UpdateInstitutionRequest(
    string InstitutionName,
    string Address,
    DateOnly EstablishmentDate,
    int AreaId,
    int InstitutionTypeId);

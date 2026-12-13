using GovBalance.Application.Common;
using GovBalance.Application.DTOs.Ambulance;
using GovBalance.Application.DTOs.Education;
using GovBalance.Application.DTOs.Healthcare;
using GovBalance.Application.DTOs.Police;
using GovBalance.Application.DTOs.Statistics;
using GovBalance.Application.Interfaces;
using GovBalance.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GovBalance.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class HealthcareController : ControllerBase
{
    private readonly IHealthcareService _healthcareService;
    private readonly IAuditService _auditService;

    public HealthcareController(IHealthcareService healthcareService, IAuditService auditService)
    {
        _healthcareService = healthcareService;
        _auditService = auditService;
    }

    [HttpGet("surgeries")]
    public async Task<ActionResult<PagedResult<SurgeryDto>>> GetSurgeries([FromQuery] SurgeryFilterQuery query, CancellationToken ct) =>
        Ok(await _healthcareService.GetSurgeriesAsync(query, ct));

    [HttpGet("analytics")]
    public async Task<ActionResult<HealthcareAnalyticsDto>> GetAnalytics([FromQuery] SurgeryFilterQuery query, CancellationToken ct) =>
        Ok(await _healthcareService.GetAnalyticsAsync(query, ct));

    [HttpGet("types")]
    public async Task<ActionResult<IReadOnlyList<SurgeryTypeDto>>> GetTypes(CancellationToken ct) =>
        Ok(await _healthcareService.GetSurgeryTypesAsync(ct));

    [HttpGet("outcomes")]
    public async Task<ActionResult<IReadOnlyList<SurgeryOutcomeDto>>> GetOutcomes(CancellationToken ct) =>
        Ok(await _healthcareService.GetSurgeryOutcomesAsync(ct));

    [Authorize(Roles = $"{SystemRoles.SuperAdmin},{SystemRoles.NationalAdministrator},{SystemRoles.GovernorateAdministrator},{SystemRoles.InstitutionManager},{SystemRoles.DataEntryOfficer}")]
    [HttpPost("surgeries")]
    public async Task<ActionResult<SurgeryDto>> CreateSurgery([FromBody] CreateSurgeryRequest request, CancellationToken ct)
    {
        var result = await _healthcareService.CreateSurgeryAsync(request, ct);
        await _auditService.LogAsync("CREATE", "Surgery", result.SurgeryId.ToString(), $"Registered surgery {result.SurgeryTypeName}.", cancellationToken: ct);
        return Ok(result);
    }

    [Authorize(Roles = $"{SystemRoles.SuperAdmin},{SystemRoles.NationalAdministrator},{SystemRoles.GovernorateAdministrator},{SystemRoles.InstitutionManager},{SystemRoles.DataEntryOfficer}")]
    [HttpPut("surgeries/{id:int}")]
    public async Task<ActionResult<SurgeryDto>> UpdateSurgery(int id, [FromBody] UpdateSurgeryRequest request, CancellationToken ct)
    {
        var result = await _healthcareService.UpdateSurgeryAsync(id, request, ct);
        await _auditService.LogAsync("UPDATE", "Surgery", id.ToString(), "Updated surgery record.", cancellationToken: ct);
        return Ok(result);
    }

    [Authorize(Roles = $"{SystemRoles.SuperAdmin},{SystemRoles.NationalAdministrator}")]
    [HttpDelete("surgeries/{id:int}")]
    public async Task<IActionResult> DeleteSurgery(int id, CancellationToken ct)
    {
        await _healthcareService.DeleteSurgeryAsync(id, ct);
        await _auditService.LogAsync("DELETE", "Surgery", id.ToString(), $"Deleted surgery {id}.", cancellationToken: ct);
        return NoContent();
    }
}

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class EducationController : ControllerBase
{
    private readonly IEducationService _educationService;
    private readonly IAuditService _auditService;

    public EducationController(IEducationService educationService, IAuditService auditService)
    {
        _educationService = educationService;
        _auditService = auditService;
    }

    [HttpGet("years")]
    public async Task<ActionResult<IReadOnlyList<AcademicYearDto>>> GetYears(CancellationToken ct) =>
        Ok(await _educationService.GetAcademicYearsAsync(ct));

    [HttpGet("students")]
    public async Task<ActionResult<PagedResult<StudentDto>>> GetStudents([FromQuery] EducationFilterQuery query, CancellationToken ct) =>
        Ok(await _educationService.GetStudentsAsync(query, ct));

    [HttpGet("results")]
    public async Task<ActionResult<PagedResult<StudentResultDto>>> GetResults([FromQuery] EducationFilterQuery query, CancellationToken ct) =>
        Ok(await _educationService.GetStudentResultsAsync(query, ct));

    [HttpGet("analytics")]
    public async Task<ActionResult<EducationAnalyticsDto>> GetAnalytics([FromQuery] EducationFilterQuery query, CancellationToken ct) =>
        Ok(await _educationService.GetAnalyticsAsync(query, ct));

    [Authorize(Roles = $"{SystemRoles.SuperAdmin},{SystemRoles.NationalAdministrator},{SystemRoles.GovernorateAdministrator},{SystemRoles.InstitutionManager},{SystemRoles.DataEntryOfficer}")]
    [HttpPost("students")]
    public async Task<ActionResult<StudentDto>> CreateStudent([FromBody] CreateStudentRequest request, CancellationToken ct)
    {
        var result = await _educationService.CreateStudentAsync(request, ct);
        await _auditService.LogAsync("CREATE", "Student", result.StudentId.ToString(), $"Registered student {result.StudentName}.", cancellationToken: ct);
        return Ok(result);
    }

    [Authorize(Roles = $"{SystemRoles.SuperAdmin},{SystemRoles.NationalAdministrator},{SystemRoles.GovernorateAdministrator},{SystemRoles.InstitutionManager},{SystemRoles.DataEntryOfficer}")]
    [HttpPost("results")]
    public async Task<ActionResult<StudentResultDto>> CreateResult([FromBody] CreateStudentResultRequest request, CancellationToken ct)
    {
        var result = await _educationService.CreateStudentResultAsync(request, ct);
        await _auditService.LogAsync("CREATE", "StudentResult", result.StudentResultId.ToString(), $"Entered result for {result.StudentName}.", cancellationToken: ct);
        return Ok(result);
    }

    [Authorize(Roles = $"{SystemRoles.SuperAdmin},{SystemRoles.NationalAdministrator},{SystemRoles.GovernorateAdministrator},{SystemRoles.InstitutionManager},{SystemRoles.DataEntryOfficer}")]
    [HttpPut("results/{id:int}")]
    public async Task<ActionResult<StudentResultDto>> UpdateResult(int id, [FromBody] UpdateStudentResultRequest request, CancellationToken ct)
    {
        var result = await _educationService.UpdateStudentResultAsync(id, request, ct);
        await _auditService.LogAsync("UPDATE", "StudentResult", id.ToString(), "Updated student result.", cancellationToken: ct);
        return Ok(result);
    }
}

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PoliceController : ControllerBase
{
    private readonly IPoliceService _policeService;
    private readonly IAuditService _auditService;

    public PoliceController(IPoliceService policeService, IAuditService auditService)
    {
        _policeService = policeService;
        _auditService = auditService;
    }

    [HttpGet("reports")]
    public async Task<ActionResult<PagedResult<PoliceReportDto>>> GetReports([FromQuery] PoliceFilterQuery query, CancellationToken ct) =>
        Ok(await _policeService.GetReportsAsync(query, ct));

    [HttpGet("analytics")]
    public async Task<ActionResult<PoliceAnalyticsDto>> GetAnalytics([FromQuery] PoliceFilterQuery query, CancellationToken ct) =>
        Ok(await _policeService.GetAnalyticsAsync(query, ct));

    [Authorize(Roles = $"{SystemRoles.SuperAdmin},{SystemRoles.NationalAdministrator},{SystemRoles.GovernorateAdministrator},{SystemRoles.InstitutionManager},{SystemRoles.DataEntryOfficer}")]
    [HttpPost("reports")]
    public async Task<ActionResult<PoliceReportDto>> CreateReport([FromBody] CreatePoliceReportRequest request, CancellationToken ct)
    {
        var result = await _policeService.CreateReportAsync(request, ct);
        await _auditService.LogAsync("CREATE", "PoliceReport", result.PoliceReportId.ToString(), $"Filed report {result.ReportCategory}.", cancellationToken: ct);
        return Ok(result);
    }

    [Authorize(Roles = $"{SystemRoles.SuperAdmin},{SystemRoles.NationalAdministrator},{SystemRoles.GovernorateAdministrator},{SystemRoles.InstitutionManager},{SystemRoles.DataEntryOfficer}")]
    [HttpPut("reports/{id:int}")]
    public async Task<ActionResult<PoliceReportDto>> UpdateReport(int id, [FromBody] UpdatePoliceReportRequest request, CancellationToken ct)
    {
        var result = await _policeService.UpdateReportAsync(id, request, ct);
        await _auditService.LogAsync("UPDATE", "PoliceReport", id.ToString(), $"Updated report status to {result.ReportStatus}.", cancellationToken: ct);
        return Ok(result);
    }
}

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AmbulanceController : ControllerBase
{
    private readonly IAmbulanceService _ambulanceService;
    private readonly IAuditService _auditService;

    public AmbulanceController(IAmbulanceService ambulanceService, IAuditService auditService)
    {
        _ambulanceService = ambulanceService;
        _auditService = auditService;
    }

    [HttpGet("incidents")]
    public async Task<ActionResult<PagedResult<AmbulanceIncidentDto>>> GetIncidents([FromQuery] AmbulanceFilterQuery query, CancellationToken ct) =>
        Ok(await _ambulanceService.GetIncidentsAsync(query, ct));

    [HttpGet("analytics")]
    public async Task<ActionResult<AmbulanceAnalyticsDto>> GetAnalytics([FromQuery] AmbulanceFilterQuery query, CancellationToken ct) =>
        Ok(await _ambulanceService.GetAnalyticsAsync(query, ct));

    [Authorize(Roles = $"{SystemRoles.SuperAdmin},{SystemRoles.NationalAdministrator},{SystemRoles.GovernorateAdministrator},{SystemRoles.InstitutionManager},{SystemRoles.DataEntryOfficer}")]
    [HttpPost("incidents")]
    public async Task<ActionResult<AmbulanceIncidentDto>> CreateIncident([FromBody] CreateAmbulanceIncidentRequest request, CancellationToken ct)
    {
        var result = await _ambulanceService.CreateIncidentAsync(request, ct);
        await _auditService.LogAsync("CREATE", "AmbulanceIncident", result.IncidentId.ToString(), $"Dispatched ambulance for {result.IncidentType}.", cancellationToken: ct);
        return Ok(result);
    }

    [Authorize(Roles = $"{SystemRoles.SuperAdmin},{SystemRoles.NationalAdministrator},{SystemRoles.GovernorateAdministrator},{SystemRoles.InstitutionManager},{SystemRoles.DataEntryOfficer}")]
    [HttpPut("incidents/{id:int}")]
    public async Task<ActionResult<AmbulanceIncidentDto>> UpdateIncident(int id, [FromBody] UpdateAmbulanceIncidentRequest request, CancellationToken ct)
    {
        var result = await _ambulanceService.UpdateIncidentAsync(id, request, ct);
        await _auditService.LogAsync("UPDATE", "AmbulanceIncident", id.ToString(), $"Updated incident status to {result.IncidentStatus}.", cancellationToken: ct);
        return Ok(result);
    }
}

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class StatisticsController : ControllerBase
{
    private readonly IStatisticsService _statService;
    private readonly IAuditService _auditService;

    public StatisticsController(IStatisticsService statService, IAuditService auditService)
    {
        _statService = statService;
        _auditService = auditService;
    }

    [HttpGet("metrics")]
    public async Task<ActionResult<IReadOnlyList<PerformanceMetricDto>>> GetMetrics(CancellationToken ct) =>
        Ok(await _statService.GetMetricsAsync(ct));

    [HttpGet("periods")]
    public async Task<ActionResult<IReadOnlyList<ReportingPeriodDto>>> GetPeriods(CancellationToken ct) =>
        Ok(await _statService.GetReportingPeriodsAsync(ct));

    [HttpGet("records")]
    public async Task<ActionResult<PagedResult<StatisticalRecordDto>>> GetRecords([FromQuery] StatisticalRecordFilterQuery query, CancellationToken ct) =>
        Ok(await _statService.GetStatisticalRecordsAsync(query, ct));

    [Authorize(Roles = $"{SystemRoles.SuperAdmin},{SystemRoles.NationalAdministrator},{SystemRoles.GovernorateAdministrator},{SystemRoles.InstitutionManager},{SystemRoles.DataEntryOfficer}")]
    [HttpPost("records")]
    public async Task<ActionResult<StatisticalRecordDto>> CreateRecord([FromBody] CreateStatisticalRecordRequest request, CancellationToken ct)
    {
        var result = await _statService.CreateStatisticalRecordAsync(request, ct);
        await _auditService.LogAsync("CREATE", "StatisticalRecord", result.RecordId.ToString(), $"Recorded metric {result.MetricName} value: {result.MetricValue}.", cancellationToken: ct);
        return Ok(result);
    }
}

using GovBalance.Application.DTOs.Dashboard;
using GovBalance.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GovBalance.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardAndComparisonService _dashboardService;

    public DashboardController(IDashboardAndComparisonService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("national")]
    public async Task<ActionResult<NationalDashboardDto>> GetNationalOverview(
        [FromQuery] DateOnly? startDate,
        [FromQuery] DateOnly? endDate,
        [FromQuery] int? populationYear,
        CancellationToken ct)
    {
        var result = await _dashboardService.GetNationalDashboardAsync(startDate, endDate, populationYear, ct);
        return Ok(result);
    }
}

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ComparisonsController : ControllerBase
{
    private readonly IDashboardAndComparisonService _dashboardService;

    public ComparisonsController(IDashboardAndComparisonService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpPost("governorates")]
    public async Task<ActionResult<GovernorateComparisonReportDto>> CompareGovernorates(
        [FromBody] GovernorateComparisonQuery query,
        CancellationToken ct)
    {
        var result = await _dashboardService.CompareGovernoratesAsync(query, ct);
        return Ok(result);
    }

    [HttpPost("institutions")]
    public async Task<ActionResult<IReadOnlyList<InstitutionComparisonItemDto>>> CompareInstitutions(
        [FromBody] InstitutionComparisonQuery query,
        CancellationToken ct)
    {
        var result = await _dashboardService.CompareInstitutionsAsync(query, ct);
        return Ok(result);
    }

    [HttpGet("periods")]
    public async Task<ActionResult<IReadOnlyList<PeriodComparisonItemDto>>> ComparePeriods(
        [FromQuery] int? governorateId,
        CancellationToken ct)
    {
        var result = await _dashboardService.ComparePeriodsAsync(governorateId, ct);
        return Ok(result);
    }
}

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly IReportExportService _exportService;

    public ReportsController(IReportExportService exportService)
    {
        _exportService = exportService;
    }

    [HttpPost("export")]
    public async Task<IActionResult> ExportReport([FromBody] ReportExportQuery query, CancellationToken ct)
    {
        var file = await _exportService.ExportAsync(query, ct);
        return File(file.Content, file.ContentType, file.FileName);
    }
}

using GovBalance.Application.Common;
using GovBalance.Application.DTOs.Geography;
using GovBalance.Application.Interfaces;
using GovBalance.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GovBalance.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class GovernoratesController : ControllerBase
{
    private readonly IGeographyService _geoService;
    private readonly IScopeAuthorizationService _scopeService;
    private readonly IAuditService _auditService;

    public GovernoratesController(IGeographyService geoService, IScopeAuthorizationService scopeService, IAuditService auditService)
    {
        _geoService = geoService;
        _scopeService = scopeService;
        _auditService = auditService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<GovernorateDto>>> GetGovernorates([FromQuery] PaginationQuery query, CancellationToken ct)
    {
        var result = await _geoService.GetGovernoratesAsync(query, ct);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<GovernorateDetailDto>> GetGovernorate(int id, CancellationToken ct)
    {
        _scopeService.EnsureCanReadGovernorate(id);
        var detail = await _geoService.GetGovernorateByIdAsync(id, ct);
        return Ok(detail);
    }

    [Authorize(Roles = $"{SystemRoles.SuperAdmin},{SystemRoles.NationalAdministrator}")]
    [HttpPost]
    public async Task<ActionResult<GovernorateDto>> CreateGovernorate([FromBody] CreateGovernorateRequest request, CancellationToken ct)
    {
        var result = await _geoService.CreateGovernorateAsync(request, ct);
        await _auditService.LogAsync("CREATE", "Governorate", result.GovernorateId.ToString(), $"Created governorate {result.GovernorateName}.", cancellationToken: ct);
        return CreatedAtAction(nameof(GetGovernorate), new { id = result.GovernorateId }, result);
    }

    [Authorize(Roles = $"{SystemRoles.SuperAdmin},{SystemRoles.NationalAdministrator},{SystemRoles.GovernorateAdministrator}")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<GovernorateDto>> UpdateGovernorate(int id, [FromBody] UpdateGovernorateRequest request, CancellationToken ct)
    {
        _scopeService.EnsureCanManageGovernorate(id);
        var result = await _geoService.UpdateGovernorateAsync(id, request, ct);
        await _auditService.LogAsync("UPDATE", "Governorate", id.ToString(), $"Updated governorate {result.GovernorateName}.", cancellationToken: ct);
        return Ok(result);
    }

    [HttpGet("{id:int}/populations")]
    public async Task<ActionResult<IReadOnlyList<GovernoratePopulationDto>>> GetPopulations(int id, CancellationToken ct)
    {
        _scopeService.EnsureCanReadGovernorate(id);
        var pops = await _geoService.GetPopulationsAsync(id, ct);
        return Ok(pops);
    }

    [Authorize(Roles = $"{SystemRoles.SuperAdmin},{SystemRoles.NationalAdministrator},{SystemRoles.GovernorateAdministrator}")]
    [HttpPost("{id:int}/populations")]
    public async Task<ActionResult<GovernoratePopulationDto>> UpsertPopulation(int id, [FromBody] UpsertGovernoratePopulationRequest request, CancellationToken ct)
    {
        _scopeService.EnsureCanManageGovernorate(id);
        var req = request with { GovernorateId = id };
        var result = await _geoService.UpsertPopulationAsync(req, ct);
        await _auditService.LogAsync("UPSERT", "GovernoratePopulation", $"{id}:{request.PopulationYear}", $"Updated population for year {request.PopulationYear}.", cancellationToken: ct);
        return Ok(result);
    }
}

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AreasController : ControllerBase
{
    private readonly IGeographyService _geoService;
    private readonly IScopeAuthorizationService _scopeService;
    private readonly IAuditService _auditService;

    public AreasController(IGeographyService geoService, IScopeAuthorizationService scopeService, IAuditService auditService)
    {
        _geoService = geoService;
        _scopeService = scopeService;
        _auditService = auditService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<AreaDto>>> GetAreas([FromQuery] PaginationQuery query, [FromQuery] int? governorateId, CancellationToken ct)
    {
        if (governorateId.HasValue)
            _scopeService.EnsureCanReadGovernorate(governorateId.Value);
        else if (_scopeService.GetScopedGovernorateId().HasValue)
            governorateId = _scopeService.GetScopedGovernorateId();

        var result = await _geoService.GetAreasAsync(query, governorateId, ct);
        return Ok(result);
    }

    [Authorize(Roles = $"{SystemRoles.SuperAdmin},{SystemRoles.NationalAdministrator},{SystemRoles.GovernorateAdministrator}")]
    [HttpPost]
    public async Task<ActionResult<AreaDto>> CreateArea([FromBody] CreateAreaRequest request, CancellationToken ct)
    {
        _scopeService.EnsureCanManageGovernorate(request.GovernorateId);
        var result = await _geoService.CreateAreaAsync(request, ct);
        await _auditService.LogAsync("CREATE", "Area", result.AreaId.ToString(), $"Created area {result.AreaName}.", cancellationToken: ct);
        return Ok(result);
    }

    [Authorize(Roles = $"{SystemRoles.SuperAdmin},{SystemRoles.NationalAdministrator},{SystemRoles.GovernorateAdministrator}")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<AreaDto>> UpdateArea(int id, [FromBody] UpdateAreaRequest request, CancellationToken ct)
    {
        _scopeService.EnsureCanManageGovernorate(request.GovernorateId);
        var result = await _geoService.UpdateAreaAsync(id, request, ct);
        await _auditService.LogAsync("UPDATE", "Area", id.ToString(), $"Updated area {result.AreaName}.", cancellationToken: ct);
        return Ok(result);
    }

    [Authorize(Roles = $"{SystemRoles.SuperAdmin},{SystemRoles.NationalAdministrator}")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteArea(int id, CancellationToken ct)
    {
        await _geoService.DeleteAreaAsync(id, ct);
        await _auditService.LogAsync("DELETE", "Area", id.ToString(), $"Deleted area {id}.", cancellationToken: ct);
        return NoContent();
    }
}

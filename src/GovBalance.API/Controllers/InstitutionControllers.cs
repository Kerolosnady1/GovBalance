using GovBalance.Application.Common;
using GovBalance.Application.DTOs.Institutions;
using GovBalance.Application.Interfaces;
using GovBalance.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GovBalance.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class InstitutionsController : ControllerBase
{
    private readonly IInstitutionService _instService;
    private readonly IScopeAuthorizationService _scopeService;
    private readonly IAuditService _auditService;

    public InstitutionsController(IInstitutionService instService, IScopeAuthorizationService scopeService, IAuditService auditService)
    {
        _instService = instService;
        _scopeService = scopeService;
        _auditService = auditService;
    }

    [HttpGet("types")]
    public async Task<ActionResult<IReadOnlyList<InstitutionTypeDto>>> GetTypes(CancellationToken ct)
    {
        var types = await _instService.GetInstitutionTypesAsync(ct);
        return Ok(types);
    }

    [Authorize(Roles = $"{SystemRoles.SuperAdmin},{SystemRoles.NationalAdministrator}")]
    [HttpPost("types")]
    public async Task<ActionResult<InstitutionTypeDto>> CreateType([FromBody] CreateInstitutionTypeRequest request, CancellationToken ct)
    {
        var result = await _instService.CreateInstitutionTypeAsync(request, ct);
        await _auditService.LogAsync("CREATE", "InstitutionType", result.InstitutionTypeId.ToString(), $"Created type {result.TypeName}.", cancellationToken: ct);
        return Ok(result);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<InstitutionDto>>> GetInstitutions(
        [FromQuery] PaginationQuery query,
        [FromQuery] int? governorateId,
        [FromQuery] int? areaId,
        [FromQuery] int? institutionTypeId,
        CancellationToken ct)
    {
        if (governorateId.HasValue)
            _scopeService.EnsureCanReadGovernorate(governorateId.Value);
        else if (_scopeService.GetScopedGovernorateId().HasValue)
            governorateId = _scopeService.GetScopedGovernorateId();

        var result = await _instService.GetInstitutionsAsync(query, governorateId, areaId, institutionTypeId, ct);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<InstitutionDetailDto>> GetInstitution(int id, CancellationToken ct)
    {
        var detail = await _instService.GetInstitutionByIdAsync(id, ct);
        _scopeService.EnsureCanReadGovernorate(detail.GovernorateId);
        return Ok(detail);
    }

    [Authorize(Roles = $"{SystemRoles.SuperAdmin},{SystemRoles.NationalAdministrator},{SystemRoles.GovernorateAdministrator}")]
    [HttpPost]
    public async Task<ActionResult<InstitutionDto>> CreateInstitution([FromBody] CreateInstitutionRequest request, CancellationToken ct)
    {
        var result = await _instService.CreateInstitutionAsync(request, ct);
        _scopeService.EnsureCanManageGovernorate(result.GovernorateId);
        await _auditService.LogAsync("CREATE", "Institution", result.InstitutionId.ToString(), $"Created institution {result.InstitutionName}.", cancellationToken: ct);
        return CreatedAtAction(nameof(GetInstitution), new { id = result.InstitutionId }, result);
    }

    [Authorize(Roles = $"{SystemRoles.SuperAdmin},{SystemRoles.NationalAdministrator},{SystemRoles.GovernorateAdministrator},{SystemRoles.InstitutionManager}")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<InstitutionDto>> UpdateInstitution(int id, [FromBody] UpdateInstitutionRequest request, CancellationToken ct)
    {
        var existing = await _instService.GetInstitutionByIdAsync(id, ct);
        _scopeService.EnsureCanManageInstitution(id, existing.GovernorateId);
        var result = await _instService.UpdateInstitutionAsync(id, request, ct);
        await _auditService.LogAsync("UPDATE", "Institution", id.ToString(), $"Updated institution {result.InstitutionName}.", cancellationToken: ct);
        return Ok(result);
    }

    [Authorize(Roles = $"{SystemRoles.SuperAdmin},{SystemRoles.NationalAdministrator}")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteInstitution(int id, CancellationToken ct)
    {
        await _instService.DeleteInstitutionAsync(id, ct);
        await _auditService.LogAsync("DELETE", "Institution", id.ToString(), $"Deleted institution {id}.", cancellationToken: ct);
        return NoContent();
    }

    [HttpGet("{id:int}/services")]
    public async Task<ActionResult<IReadOnlyList<InstitutionServiceDto>>> GetServices(int id, CancellationToken ct)
    {
        var services = await _instService.GetInstitutionServicesAsync(id, null, null, ct);
        return Ok(services);
    }

    [Authorize(Roles = $"{SystemRoles.SuperAdmin},{SystemRoles.NationalAdministrator},{SystemRoles.GovernorateAdministrator},{SystemRoles.InstitutionManager}")]
    [HttpPost("{id:int}/services")]
    public async Task<ActionResult<InstitutionServiceDto>> AssignService(int id, [FromBody] AssignServiceRequest request, CancellationToken ct)
    {
        var inst = await _instService.GetInstitutionByIdAsync(id, ct);
        _scopeService.EnsureCanManageInstitution(id, inst.GovernorateId);
        var req = request with { InstitutionId = id };
        var result = await _instService.AssignServiceAsync(req, ct);
        await _auditService.LogAsync("ASSIGN", "InstitutionService", result.InstitutionServiceId.ToString(), $"Assigned service {result.ServiceName} to {result.InstitutionName}.", cancellationToken: ct);
        return Ok(result);
    }

    [Authorize(Roles = $"{SystemRoles.SuperAdmin},{SystemRoles.NationalAdministrator},{SystemRoles.GovernorateAdministrator},{SystemRoles.InstitutionManager}")]
    [HttpDelete("{id:int}/services/{serviceId:int}")]
    public async Task<IActionResult> RemoveService(int id, int serviceId, CancellationToken ct)
    {
        var inst = await _instService.GetInstitutionByIdAsync(id, ct);
        _scopeService.EnsureCanManageInstitution(id, inst.GovernorateId);
        await _instService.RemoveInstitutionServiceAsync(serviceId, ct);
        await _auditService.LogAsync("REMOVE", "InstitutionService", serviceId.ToString(), $"Removed service from institution {id}.", cancellationToken: ct);
        return NoContent();
    }
}

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ServicesController : ControllerBase
{
    private readonly IInstitutionService _instService;
    private readonly IAuditService _auditService;

    public ServicesController(IInstitutionService instService, IAuditService auditService)
    {
        _instService = instService;
        _auditService = auditService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ServiceTypeDto>>> GetServices([FromQuery] PaginationQuery query, [FromQuery] string? category, CancellationToken ct)
    {
        var result = await _instService.GetServiceTypesAsync(query, category, ct);
        return Ok(result);
    }

    [Authorize(Roles = $"{SystemRoles.SuperAdmin},{SystemRoles.NationalAdministrator}")]
    [HttpPost]
    public async Task<ActionResult<ServiceTypeDto>> CreateService([FromBody] CreateServiceTypeRequest request, CancellationToken ct)
    {
        var result = await _instService.CreateServiceTypeAsync(request, ct);
        await _auditService.LogAsync("CREATE", "ServiceType", result.ServiceTypeId.ToString(), $"Created service type {result.ServiceName}.", cancellationToken: ct);
        return Ok(result);
    }

    [Authorize(Roles = $"{SystemRoles.SuperAdmin},{SystemRoles.NationalAdministrator}")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ServiceTypeDto>> UpdateService(int id, [FromBody] UpdateServiceTypeRequest request, CancellationToken ct)
    {
        var result = await _instService.UpdateServiceTypeAsync(id, request, ct);
        await _auditService.LogAsync("UPDATE", "ServiceType", id.ToString(), $"Updated service type {result.ServiceName}.", cancellationToken: ct);
        return Ok(result);
    }
}

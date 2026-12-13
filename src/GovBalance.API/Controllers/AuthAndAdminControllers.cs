using System.Security.Claims;
using GovBalance.Application.Common;
using GovBalance.Application.DTOs.Auth;
using GovBalance.Application.Interfaces;
using GovBalance.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GovBalance.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ICurrentUserService _currentUser;
    private readonly IAuditService _auditService;

    public AuthController(IAuthService authService, ICurrentUserService currentUser, IAuditService auditService)
    {
        _authService = authService;
        _currentUser = currentUser;
        _auditService = auditService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var result = await _authService.LoginAsync(request, ct);
        await _auditService.LogAsync("LOGIN", "User", result.User.Id.ToString(), $"User {request.Email} logged in.", cancellationToken: ct);
        return Ok(result);
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResponse>> Refresh([FromBody] RefreshTokenRequest request, CancellationToken ct)
    {
        var result = await _authService.RefreshAsync(request, ct);
        return Ok(result);
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] RefreshTokenRequest request, CancellationToken ct)
    {
        await _authService.LogoutAsync(request.RefreshToken, ct);
        if (_currentUser.UserId.HasValue)
            await _auditService.LogAsync("LOGOUT", "User", _currentUser.UserId.Value.ToString(), "User logged out.", cancellationToken: ct);
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> GetMe(CancellationToken ct)
    {
        var users = await _authService.GetUsersAsync(new PaginationQuery { Search = _currentUser.Email, PageSize = 1 }, ct);
        var me = users.Items.FirstOrDefault();
        if (me == null) return NotFound("User profile not found.");
        return Ok(me);
    }
}

[Authorize(Roles = $"{SystemRoles.SuperAdmin},{SystemRoles.NationalAdministrator}")]
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IAuditService _auditService;

    public UsersController(IAuthService authService, IAuditService auditService)
    {
        _authService = authService;
        _auditService = auditService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<UserDto>>> GetUsers([FromQuery] PaginationQuery query, CancellationToken ct)
    {
        var result = await _authService.GetUsersAsync(query, ct);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<UserDto>> CreateUser([FromBody] CreateUserRequest request, CancellationToken ct)
    {
        var user = await _authService.CreateUserAsync(request, ct);
        await _auditService.LogAsync("CREATE", "User", user.Id.ToString(), $"Created user {user.Email} with role {user.Role}.", cancellationToken: ct);
        return CreatedAtAction(nameof(GetUsers), new { id = user.Id }, user);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<UserDto>> UpdateUser(int id, [FromBody] UpdateUserRequest request, CancellationToken ct)
    {
        var user = await _authService.UpdateUserAsync(id, request, ct);
        await _auditService.LogAsync("UPDATE", "User", id.ToString(), $"Updated user {user.Email}.", cancellationToken: ct);
        return Ok(user);
    }
}

[Authorize(Roles = $"{SystemRoles.SuperAdmin},{SystemRoles.NationalAdministrator}")]
[ApiController]
[Route("api/[controller]")]
public class AuditLogsController : ControllerBase
{
    private readonly IAuditService _auditService;

    public AuditLogsController(IAuditService auditService)
    {
        _auditService = auditService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<AuditLogDto>>> GetLogs([FromQuery] PaginationQuery query, CancellationToken ct)
    {
        var result = await _auditService.GetLogsAsync(query, ct);
        return Ok(result);
    }
}

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class SettingsController : ControllerBase
{
    private readonly IGradingConfigurationService _gradingService;
    private readonly IAuditService _auditService;

    public SettingsController(IGradingConfigurationService gradingService, IAuditService auditService)
    {
        _gradingService = gradingService;
        _auditService = auditService;
    }

    [HttpGet("grading")]
    public async Task<ActionResult<GradingConfigurationDto>> GetGrading(CancellationToken ct)
    {
        var config = await _gradingService.GetConfigurationAsync(ct);
        return Ok(config);
    }

    [Authorize(Roles = $"{SystemRoles.SuperAdmin},{SystemRoles.NationalAdministrator}")]
    [HttpPut("grading")]
    public async Task<ActionResult<GradingConfigurationDto>> UpdateGrading([FromBody] GradingConfigurationDto dto, CancellationToken ct)
    {
        var updated = await _gradingService.UpdateConfigurationAsync(dto, ct);
        await _auditService.LogAsync("UPDATE", "SystemSetting", "GradingConfiguration", "Updated grading policy configuration.", cancellationToken: ct);
        return Ok(updated);
    }
}

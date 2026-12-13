using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using GovBalance.Application.Common;
using GovBalance.Application.DTOs.Auth;
using GovBalance.Application.Interfaces;
using GovBalance.Infrastructure.Identity;
using GovBalance.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace GovBalance.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> _users;
    private readonly RoleManager<AppRole> _roles;
    private readonly IConfiguration _config;
    private readonly GovBalanceDbContext _db;

    public AuthService(UserManager<AppUser> users, RoleManager<AppRole> roles,
        IConfiguration config, GovBalanceDbContext db)
    {
        _users = users; _roles = roles; _config = config; _db = db;
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _users.FindByEmailAsync(request.Email)
                   ?? throw new Domain.Exceptions.NotFoundException("Invalid credentials.");
        if (!await _users.CheckPasswordAsync(user, request.Password))
            throw new Domain.Exceptions.NotFoundException("Invalid credentials.");
        if (!user.IsActive)
            throw new Domain.Exceptions.ForbiddenScopeException("Account is disabled.");
        return await BuildAuthResponseAsync(user, cancellationToken);
    }

    public async Task<AuthResponse> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default)
    {
        var rt = await _db.Set<RefreshToken>()
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Token == request.RefreshToken, cancellationToken)
            ?? throw new Domain.Exceptions.NotFoundException("Invalid refresh token.");
        if (!rt.IsActive)
            throw new Domain.Exceptions.NotFoundException("Refresh token expired or revoked.");
        rt.RevokedAtUtc = DateTime.UtcNow;
        var response = await BuildAuthResponseAsync(rt.User, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
        return response;
    }

    public async Task LogoutAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        var rt = await _db.Set<RefreshToken>().FirstOrDefaultAsync(r => r.Token == refreshToken, cancellationToken);
        if (rt != null) { rt.RevokedAtUtc = DateTime.UtcNow; await _db.SaveChangesAsync(cancellationToken); }
    }

    public async Task<UserDto> GetCurrentUserAsync(CancellationToken cancellationToken = default)
        => throw new InvalidOperationException("Use ICurrentUserService + GetUserByIdAsync.");

    public async Task<PagedResult<UserDto>> GetUsersAsync(PaginationQuery query, CancellationToken cancellationToken = default)
    {
        var q = _users.Users.AsQueryable();
        if (!string.IsNullOrWhiteSpace(query.Search))
            q = q.Where(u => u.Email!.Contains(query.Search) || u.FullName.Contains(query.Search));
        var total = await q.CountAsync(cancellationToken);
        var items = await q.OrderBy(u => u.Email)
            .Skip((query.PageNumber - 1) * query.PageSize).Take(query.PageSize)
            .ToListAsync(cancellationToken);
        var dtos = new List<UserDto>();
        foreach (var u in items)
        {
            var role = (await _users.GetRolesAsync(u)).FirstOrDefault() ?? "";
            dtos.Add(await MapUserDtoAsync(u, role));
        }
        return new PagedResult<UserDto> { Items = dtos, TotalCount = total, PageNumber = query.PageNumber, PageSize = query.PageSize };
    }

    public async Task<UserDto> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
    {
        if (!await _roles.RoleExistsAsync(request.Role))
            throw new Domain.Exceptions.DomainValidationException($"Role '{request.Role}' does not exist.");
        var user = new AppUser
        {
            UserName = request.Email, Email = request.Email, FullName = request.FullName,
            AssignedGovernorateId = request.AssignedGovernorateId, AssignedInstitutionId = request.AssignedInstitutionId
        };
        var result = await _users.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            throw new Domain.Exceptions.DomainValidationException(string.Join("; ", result.Errors.Select(e => e.Description)));
        await _users.AddToRoleAsync(user, request.Role);
        return await MapUserDtoAsync(user, request.Role);
    }

    public async Task<UserDto> UpdateUserAsync(int userId, UpdateUserRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _users.FindByIdAsync(userId.ToString())
                   ?? throw new Domain.Exceptions.NotFoundException($"User {userId} not found.");
        user.FullName = request.FullName;
        user.IsActive = request.IsActive;
        user.AssignedGovernorateId = request.AssignedGovernorateId;
        user.AssignedInstitutionId = request.AssignedInstitutionId;
        if (!string.IsNullOrWhiteSpace(request.NewPassword))
        {
            var token = await _users.GeneratePasswordResetTokenAsync(user);
            var r = await _users.ResetPasswordAsync(user, token, request.NewPassword);
            if (!r.Succeeded) throw new Domain.Exceptions.DomainValidationException(string.Join("; ", r.Errors.Select(e => e.Description)));
        }
        await _users.UpdateAsync(user);
        if (!string.IsNullOrWhiteSpace(request.Role))
        {
            var currentRoles = await _users.GetRolesAsync(user);
            await _users.RemoveFromRolesAsync(user, currentRoles);
            await _users.AddToRoleAsync(user, request.Role);
        }
        var role = (await _users.GetRolesAsync(user)).FirstOrDefault() ?? "";
        return await MapUserDtoAsync(user, role);
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private async Task<AuthResponse> BuildAuthResponseAsync(AppUser user, CancellationToken ct)
    {
        var roles = await _users.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? "";
        var accessToken = GenerateAccessToken(user, roles);
        var refreshTokenStr = GenerateRefreshTokenString();
        var rt = new RefreshToken
        {
            UserId = user.Id, Token = refreshTokenStr,
            CreatedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(int.Parse(_config["Jwt:RefreshTokenExpiryDays"] ?? "30"))
        };
        _db.Set<RefreshToken>().Add(rt);
        await _db.SaveChangesAsync(ct);
        var userDto = await MapUserDtoAsync(user, role);
        return new AuthResponse(accessToken, refreshTokenStr, rt.ExpiresAtUtc, userDto);
    }

    private string GenerateAccessToken(AppUser user, IList<string> roles)
    {
        var keyString = _config["Jwt:Key"] ?? _config["Jwt:SigningKey"] ?? "GovBalance_Development_Replace_Via_Environment_Variable_At_Least_64_Chars_Long!";
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new("fullName", user.FullName),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
        if (user.AssignedGovernorateId.HasValue)
            claims.Add(new Claim("assignedGovernorateId", user.AssignedGovernorateId.Value.ToString()));
        if (user.AssignedInstitutionId.HasValue)
            claims.Add(new Claim("assignedInstitutionId", user.AssignedInstitutionId.Value.ToString()));
        var expirySeconds = int.Parse(_config["Jwt:AccessTokenExpirySeconds"] ?? "3600");
        return new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"] ?? "GovBalance.API", audience: _config["Jwt:Audience"] ?? "GovBalance.Client",
            claims: claims, expires: DateTime.UtcNow.AddSeconds(expirySeconds), signingCredentials: creds));
    }

    private static string GenerateRefreshTokenString()
    {
        var bytes = new byte[64]; RandomNumberGenerator.Fill(bytes); return Convert.ToBase64String(bytes);
    }

    private async Task<UserDto> MapUserDtoAsync(AppUser user, string role)
    {
        string? govName = null, instName = null;
        if (user.AssignedGovernorateId.HasValue)
            govName = (await _db.Governorates.FindAsync(user.AssignedGovernorateId.Value))?.GovernorateName;
        if (user.AssignedInstitutionId.HasValue)
            instName = (await _db.Institutions.FindAsync(user.AssignedInstitutionId.Value))?.InstitutionName;
        return new UserDto(user.Id, user.Email!, user.FullName, role,
            user.AssignedGovernorateId, govName, user.AssignedInstitutionId, instName,
            user.IsActive, user.CreatedAtUtc);
    }
}

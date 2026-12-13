namespace GovBalance.Application.DTOs.Auth;

public record LoginRequest(string Email, string Password);

public record RefreshTokenRequest(string RefreshToken);

public record AuthResponse(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAtUtc,
    UserDto User);

public record UserDto(
    int Id,
    string Email,
    string FullName,
    string Role,
    int? AssignedGovernorateId,
    string? AssignedGovernorateName,
    int? AssignedInstitutionId,
    string? AssignedInstitutionName,
    bool IsActive,
    DateTime CreatedAtUtc);

public record CreateUserRequest(
    string Email,
    string FullName,
    string Password,
    string Role,
    int? AssignedGovernorateId,
    int? AssignedInstitutionId);

public record UpdateUserRequest(
    string FullName,
    string Role,
    int? AssignedGovernorateId,
    int? AssignedInstitutionId,
    bool IsActive,
    string? NewPassword);

public record AuditLogDto(
    long AuditLogId,
    int? UserId,
    string? UserEmail,
    string? UserRole,
    string Action,
    string EntityName,
    string EntityId,
    string? Summary,
    string? OldValuesJson,
    string? NewValuesJson,
    DateTime TimestampUtc,
    string? IpAddress);

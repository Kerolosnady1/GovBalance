using System.Text.Json;
using GovBalance.Application.Common;
using GovBalance.Application.DTOs.Auth;
using GovBalance.Application.Interfaces;
using GovBalance.Domain.Constants;
using GovBalance.Domain.Exceptions;
using GovBalance.Infrastructure.Persistence;
using GovBalance.Infrastructure.Persistence.Infra;
using Microsoft.EntityFrameworkCore;

namespace GovBalance.Infrastructure.Services;

public class ScopeAuthorizationService(ICurrentUserService currentUser) : IScopeAuthorizationService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public bool IsNationalScope() =>
        currentUser.Role is SystemRoles.SuperAdmin or SystemRoles.NationalAdministrator or SystemRoles.AnalystViewer;

    public int? GetScopedGovernorateId() =>
        currentUser.Role == SystemRoles.GovernorateAdministrator
            ? currentUser.AssignedGovernorateId
            : currentUser.Role is SystemRoles.InstitutionManager or SystemRoles.DataEntryOfficer && !currentUser.AssignedInstitutionId.HasValue
                ? currentUser.AssignedGovernorateId
                : null;

    public int? GetScopedInstitutionId() =>
        currentUser.Role is SystemRoles.InstitutionManager or SystemRoles.DataEntryOfficer
            ? currentUser.AssignedInstitutionId
            : null;

    public void EnsureCanReadGovernorate(int governorateId)
    {
        if (IsNationalScope())
        {
            return;
        }

        var scopedGovId = GetScopedGovernorateId();
        if (scopedGovId.HasValue && scopedGovId.Value == governorateId)
        {
            return;
        }

        // Institution-scoped users may read their own governorate only if explicitly resolved at caller via institution scope.
        if (currentUser.AssignedGovernorateId.HasValue && currentUser.AssignedGovernorateId.Value == governorateId)
        {
            return;
        }

        throw new ForbiddenScopeException("You do not have access to records outside your assigned governorate scope.");
    }

    public void EnsureCanManageGovernorate(int governorateId)
    {
        if (currentUser.Role is SystemRoles.SuperAdmin or SystemRoles.NationalAdministrator)
        {
            return;
        }

        if (currentUser.Role == SystemRoles.GovernorateAdministrator &&
            currentUser.AssignedGovernorateId == governorateId)
        {
            return;
        }

        throw new ForbiddenScopeException("You do not have permission to modify resources in this governorate.");
    }

    public void EnsureCanManageInstitution(int institutionId, int governorateId)
    {
        if (currentUser.Role is SystemRoles.SuperAdmin or SystemRoles.NationalAdministrator)
        {
            return;
        }

        if (currentUser.Role == SystemRoles.GovernorateAdministrator &&
            currentUser.AssignedGovernorateId == governorateId)
        {
            return;
        }

        if (currentUser.Role == SystemRoles.InstitutionManager &&
            currentUser.AssignedInstitutionId == institutionId)
        {
            return;
        }

        throw new ForbiddenScopeException("You do not have permission to manage this institution.");
    }

    public void EnsureCanWriteOperationalRecord(int institutionId, int governorateId)
    {
        if (currentUser.Role is SystemRoles.SuperAdmin or SystemRoles.NationalAdministrator)
        {
            return;
        }

        if (currentUser.Role == SystemRoles.GovernorateAdministrator &&
            currentUser.AssignedGovernorateId == governorateId)
        {
            return;
        }

        if (currentUser.Role is SystemRoles.InstitutionManager or SystemRoles.DataEntryOfficer)
        {
            if (currentUser.AssignedInstitutionId.HasValue && currentUser.AssignedInstitutionId.Value == institutionId)
            {
                return;
            }

            if (!currentUser.AssignedInstitutionId.HasValue &&
                currentUser.AssignedGovernorateId.HasValue &&
                currentUser.AssignedGovernorateId.Value == governorateId)
            {
                return;
            }
        }

        throw new ForbiddenScopeException("You do not have permission to modify operational records outside your assigned scope.");
    }
}

public class AuditService(GovBalanceDbContext db, ICurrentUserService currentUser) : IAuditService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task LogAsync(
        string action,
        string entityName,
        string entityId,
        string summary,
        object? oldValues = null,
        object? newValues = null,
        CancellationToken cancellationToken = default)
    {
        var log = new AuditLog
        {
            UserId = currentUser.UserId,
            UserEmail = currentUser.Email,
            UserRole = currentUser.Role,
            Action = action,
            EntityName = entityName,
            EntityId = entityId,
            Summary = summary,
            OldValuesJson = oldValues is null ? null : JsonSerializer.Serialize(oldValues, JsonOptions),
            NewValuesJson = newValues is null ? null : JsonSerializer.Serialize(newValues, JsonOptions),
            TimestampUtc = DateTime.UtcNow,
            IpAddress = currentUser.IpAddress
        };

        db.AuditLogs.Add(log);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<PagedResult<AuditLogDto>> GetLogsAsync(PaginationQuery query, CancellationToken cancellationToken = default)
    {
        var q = db.AuditLogs.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            q = q.Where(x =>
                (x.UserEmail != null && x.UserEmail.Contains(term)) ||
                x.EntityName.Contains(term) ||
                x.Action.Contains(term) ||
                (x.Summary != null && x.Summary.Contains(term)));
        }

        return await q
            .OrderByDescending(x => x.TimestampUtc)
            .Select(x => new AuditLogDto(
                x.AuditLogId,
                x.UserId,
                x.UserEmail,
                x.UserRole,
                x.Action,
                x.EntityName,
                x.EntityId,
                x.Summary,
                x.OldValuesJson,
                x.NewValuesJson,
                x.TimestampUtc,
                x.IpAddress))
            .ToPagedResultAsync(query, cancellationToken);
    }
}

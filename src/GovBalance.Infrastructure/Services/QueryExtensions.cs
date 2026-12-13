using GovBalance.Application.Common;
using GovBalance.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GovBalance.Infrastructure.Services;

internal static class QueryExtensions
{
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query,
        PaginationQuery pagination,
        CancellationToken cancellationToken = default)
    {
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<T>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize
        };
    }

    public static IQueryable<Institution> ApplyScope(
        this IQueryable<Institution> query,
        int? scopedGovId,
        int? scopedInstId)
    {
        if (scopedInstId.HasValue)
        {
            return query.Where(i => i.InstitutionId == scopedInstId.Value);
        }

        if (scopedGovId.HasValue)
        {
            return query.Where(i => i.Area.GovernorateId == scopedGovId.Value);
        }

        return query;
    }

    public static bool IsDescending(string? sortDirection) =>
        string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase);
}

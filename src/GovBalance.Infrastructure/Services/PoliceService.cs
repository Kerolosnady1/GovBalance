using GovBalance.Application.Common;
using GovBalance.Application.DTOs.Police;
using GovBalance.Application.Interfaces;
using GovBalance.Application.Services;
using GovBalance.Domain.Constants;
using GovBalance.Domain.Entities;
using GovBalance.Domain.Exceptions;
using GovBalance.Domain.Policies;
using GovBalance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GovBalance.Infrastructure.Services;

public class PoliceService : IPoliceService
{
    private readonly GovBalanceDbContext _db;
    public PoliceService(GovBalanceDbContext db) => _db = db;

    public async Task<PagedResult<PoliceReportDto>> GetReportsAsync(PoliceFilterQuery query, CancellationToken ct = default)
    {
        var q = _db.PoliceReports
            .Include(r => r.InstitutionService).ThenInclude(isvc => isvc.Institution)
                .ThenInclude(i => i.Area).ThenInclude(a => a.Governorate)
            .Include(r => r.InstitutionService).ThenInclude(isvc => isvc.ServiceType)
            .AsQueryable();
        if (query.GovernorateId.HasValue)
            q = q.Where(r => r.InstitutionService.Institution.Area.GovernorateId == query.GovernorateId.Value);
        if (query.InstitutionId.HasValue)
            q = q.Where(r => r.InstitutionService.InstitutionId == query.InstitutionId.Value);
        if (!string.IsNullOrWhiteSpace(query.ReportStatus)) q = q.Where(r => r.ReportStatus == query.ReportStatus);
        if (!string.IsNullOrWhiteSpace(query.ReportCategory)) q = q.Where(r => r.ReportCategory == query.ReportCategory);
        if (query.StartDate.HasValue) q = q.Where(r => r.ReportDate >= query.StartDate.Value);
        if (query.EndDate.HasValue) q = q.Where(r => r.ReportDate <= query.EndDate.Value);
        var total = await q.CountAsync(ct);
        var items = await q.OrderByDescending(r => r.ReportDate)
            .Skip((query.PageNumber - 1) * query.PageSize).Take(query.PageSize).ToListAsync(ct);
        var dtos = items.Select(r => new PoliceReportDto(
            r.PoliceReportId, r.ReportDate, r.ReportCategory, r.ReportStatus,
            r.InstitutionServiceId, r.InstitutionService.InstitutionId,
            r.InstitutionService.Institution.InstitutionName,
            r.InstitutionService.Institution.Area.GovernorateId,
            r.InstitutionService.Institution.Area.Governorate.GovernorateName,
            r.InstitutionService.ServiceTypeId, r.InstitutionService.ServiceType.ServiceName)).ToList();
        return new PagedResult<PoliceReportDto> { Items = dtos, TotalCount = total, PageNumber = query.PageNumber, PageSize = query.PageSize };
    }

    public async Task<PoliceReportDto> CreateReportAsync(CreatePoliceReportRequest request, CancellationToken ct = default)
    {
        if (!DomainStatuses.PoliceReport.Allowed.Contains(request.ReportStatus))
            throw new DomainValidationException($"Invalid report status '{request.ReportStatus}'.");
        var instSvc = await _db.InstitutionServices
            .Include(s => s.Institution).ThenInclude(i => i.InstitutionType)
            .Include(s => s.ServiceType)
            .FirstOrDefaultAsync(s => s.InstitutionServiceId == request.InstitutionServiceId, ct)
            ?? throw new NotFoundException($"Institution service {request.InstitutionServiceId} not found.");
        if (!InstitutionCompatibilityPolicy.IsPoliceInstitution(instSvc.Institution.InstitutionType.TypeName))
            throw new DomainValidationException("Police reports can only be registered for police institutions.");
        if (!InstitutionCompatibilityPolicy.IsPoliceService(instSvc.ServiceType.ServiceName, instSvc.ServiceType.ServiceCategory ?? ""))
            throw new DomainValidationException("The selected service is not a police service.");
        var entity = new PoliceReport
        {
            InstitutionServiceId = request.InstitutionServiceId,
            ReportDate = request.ReportDate, ReportCategory = request.ReportCategory, ReportStatus = request.ReportStatus
        };
        _db.PoliceReports.Add(entity);
        await _db.SaveChangesAsync(ct);
        return await GetReportDtoAsync(entity.PoliceReportId, ct);
    }

    public async Task<PoliceReportDto> UpdateReportAsync(int reportId, UpdatePoliceReportRequest request, CancellationToken ct = default)
    {
        if (!DomainStatuses.PoliceReport.Allowed.Contains(request.ReportStatus))
            throw new DomainValidationException($"Invalid report status '{request.ReportStatus}'.");
        var entity = await _db.PoliceReports.FindAsync(new object[] { reportId }, ct)
                     ?? throw new NotFoundException($"Police report {reportId} not found.");
        entity.ReportDate = request.ReportDate;
        entity.ReportCategory = request.ReportCategory;
        entity.ReportStatus = request.ReportStatus;
        await _db.SaveChangesAsync(ct);
        return await GetReportDtoAsync(entity.PoliceReportId, ct);
    }

    public async Task DeleteReportAsync(int reportId, CancellationToken ct = default)
    {
        var entity = await _db.PoliceReports.FindAsync(new object[] { reportId }, ct)
                     ?? throw new NotFoundException($"Police report {reportId} not found.");
        _db.PoliceReports.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<PoliceAnalyticsDto> GetAnalyticsAsync(PoliceFilterQuery query, CancellationToken ct = default)
    {
        var q = _db.PoliceReports
            .Include(r => r.InstitutionService).ThenInclude(isvc => isvc.Institution)
                .ThenInclude(i => i.Area).ThenInclude(a => a.Governorate)
            .AsQueryable();
        if (query.GovernorateId.HasValue) q = q.Where(r => r.InstitutionService.Institution.Area.GovernorateId == query.GovernorateId.Value);
        if (query.InstitutionId.HasValue) q = q.Where(r => r.InstitutionService.InstitutionId == query.InstitutionId.Value);
        if (query.StartDate.HasValue) q = q.Where(r => r.ReportDate >= query.StartDate.Value);
        if (query.EndDate.HasValue) q = q.Where(r => r.ReportDate <= query.EndDate.Value);

        var reports = await q.ToListAsync(ct);
        var total = reports.Count;
        var resolved = reports.Count(r => r.ReportStatus == DomainStatuses.PoliceReport.Resolved);
        var underInv = reports.Count(r => r.ReportStatus == DomainStatuses.PoliceReport.UnderInvestigation);
        var unresolved = reports.Count(r => r.ReportStatus == DomainStatuses.PoliceReport.Unresolved);

        var byCategory = reports.GroupBy(r => r.ReportCategory)
            .Select(g => new ReportCategoryDistributionDto(g.Key,
                g.Count(),
                g.Count(r => r.ReportStatus == DomainStatuses.PoliceReport.Resolved),
                g.Count(r => r.ReportStatus == DomainStatuses.PoliceReport.UnderInvestigation),
                g.Count(r => r.ReportStatus == DomainStatuses.PoliceReport.Unresolved)))
            .OrderByDescending(x => x.Count).ToList();

        var byStation = reports.GroupBy(r => new { r.InstitutionService.InstitutionId, r.InstitutionService.Institution.InstitutionName, r.InstitutionService.Institution.Area.GovernorateId, GovName = r.InstitutionService.Institution.Area.Governorate.GovernorateName })
            .Select(g =>
            {
                var gr = g.Count(r => r.ReportStatus == DomainStatuses.PoliceReport.Resolved);
                return new PoliceStationSummaryDto(g.Key.InstitutionId, g.Key.InstitutionName, g.Key.GovernorateId, g.Key.GovName,
                    g.Count(), gr,
                    g.Count(r => r.ReportStatus == DomainStatuses.PoliceReport.UnderInvestigation),
                    g.Count(r => r.ReportStatus == DomainStatuses.PoliceReport.Unresolved),
                    AnalyticsCalculator.SafePercentage(gr, g.Count()));
            }).OrderByDescending(x => x.TotalReports).ToList();

        var byGov = reports.GroupBy(r => new { r.InstitutionService.Institution.Area.GovernorateId, GovName = r.InstitutionService.Institution.Area.Governorate.GovernorateName })
            .Select(g =>
            {
                var gr = g.Count(r => r.ReportStatus == DomainStatuses.PoliceReport.Resolved);
                var sCount = g.Select(r => r.InstitutionService.InstitutionId).Distinct().Count();
                return new GovernoratePoliceSummaryDto(g.Key.GovernorateId, g.Key.GovName, sCount, g.Count(), gr,
                    g.Count(r => r.ReportStatus == DomainStatuses.PoliceReport.UnderInvestigation),
                    g.Count(r => r.ReportStatus == DomainStatuses.PoliceReport.Unresolved),
                    AnalyticsCalculator.SafePercentage(gr, g.Count()));
            }).OrderByDescending(x => x.TotalReports).ToList();

        var trends = reports.GroupBy(r => new { r.ReportDate.Year, r.ReportDate.Month })
            .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
            .Select(g =>
            {
                var gr = g.Count(r => r.ReportStatus == DomainStatuses.PoliceReport.Resolved);
                return new PoliceTrendPointDto($"{g.Key.Year}-{g.Key.Month:D2}", g.Count(), gr,
                    g.Count(r => r.ReportStatus == DomainStatuses.PoliceReport.UnderInvestigation),
                    g.Count(r => r.ReportStatus == DomainStatuses.PoliceReport.Unresolved),
                    AnalyticsCalculator.SafePercentage(gr, g.Count()));
            }).ToList();

        return new PoliceAnalyticsDto(total, resolved, underInv, unresolved,
            AnalyticsCalculator.SafePercentage(resolved, total), byCategory, byStation, byGov, trends);
    }

    private async Task<PoliceReportDto> GetReportDtoAsync(int id, CancellationToken ct)
    {
        var r = await _db.PoliceReports
            .Include(r => r.InstitutionService).ThenInclude(isvc => isvc.Institution)
                .ThenInclude(i => i.Area).ThenInclude(a => a.Governorate)
            .Include(r => r.InstitutionService).ThenInclude(isvc => isvc.ServiceType)
            .FirstAsync(r => r.PoliceReportId == id, ct);
        return new PoliceReportDto(r.PoliceReportId, r.ReportDate, r.ReportCategory, r.ReportStatus,
            r.InstitutionServiceId, r.InstitutionService.InstitutionId,
            r.InstitutionService.Institution.InstitutionName,
            r.InstitutionService.Institution.Area.GovernorateId,
            r.InstitutionService.Institution.Area.Governorate.GovernorateName,
            r.InstitutionService.ServiceTypeId, r.InstitutionService.ServiceType.ServiceName);
    }
}

using GovBalance.Application.Common;
using GovBalance.Application.DTOs.Ambulance;
using GovBalance.Application.Interfaces;
using GovBalance.Application.Services;
using GovBalance.Domain.Constants;
using GovBalance.Domain.Entities;
using GovBalance.Domain.Exceptions;
using GovBalance.Domain.Policies;
using GovBalance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GovBalance.Infrastructure.Services;

public class AmbulanceService : IAmbulanceService
{
    private readonly GovBalanceDbContext _db;
    public AmbulanceService(GovBalanceDbContext db) => _db = db;

    public async Task<PagedResult<AmbulanceIncidentDto>> GetIncidentsAsync(AmbulanceFilterQuery query, CancellationToken ct = default)
    {
        var q = _db.AmbulanceIncidents
            .AsNoTracking()
            .Include(i => i.InstitutionService).ThenInclude(isvc => isvc.Institution)
                .ThenInclude(inst => inst.Area).ThenInclude(a => a.Governorate)
            .Include(i => i.InstitutionService).ThenInclude(isvc => isvc.ServiceType)
            .AsQueryable();
        if (query.GovernorateId.HasValue)
            q = q.Where(i => i.InstitutionService.Institution.Area.GovernorateId == query.GovernorateId.Value);
        if (query.InstitutionId.HasValue)
            q = q.Where(i => i.InstitutionService.InstitutionId == query.InstitutionId.Value);
        if (!string.IsNullOrWhiteSpace(query.IncidentStatus)) q = q.Where(i => i.IncidentStatus == query.IncidentStatus);
        if (!string.IsNullOrWhiteSpace(query.IncidentType)) q = q.Where(i => i.IncidentType == query.IncidentType);
        if (query.StartDate.HasValue) q = q.Where(i => i.IncidentDate >= query.StartDate.Value);
        if (query.EndDate.HasValue) q = q.Where(i => i.IncidentDate <= query.EndDate.Value);
        var total = await q.CountAsync(ct);
        var items = await q.OrderByDescending(i => i.IncidentDate)
            .Skip((query.PageNumber - 1) * query.PageSize).Take(query.PageSize).ToListAsync(ct);
        var dtos = items.Select(i => MapDto(i)).ToList();
        return new PagedResult<AmbulanceIncidentDto> { Items = dtos, TotalCount = total, PageNumber = query.PageNumber, PageSize = query.PageSize };
    }

    public async Task<AmbulanceIncidentDto> CreateIncidentAsync(CreateAmbulanceIncidentRequest request, CancellationToken ct = default)
    {
        if (!DomainStatuses.AmbulanceIncident.Allowed.Contains(request.IncidentStatus))
            throw new DomainValidationException($"Invalid incident status '{request.IncidentStatus}'.");
        if (request.ResponseTimeMinutes.HasValue && request.ResponseTimeMinutes.Value < 0)
            throw new DomainValidationException("Response time cannot be negative.");
        var instSvc = await _db.InstitutionServices
            .Include(s => s.Institution).ThenInclude(i => i.InstitutionType)
            .Include(s => s.ServiceType)
            .FirstOrDefaultAsync(s => s.InstitutionServiceId == request.InstitutionServiceId, ct)
            ?? throw new NotFoundException($"Institution service {request.InstitutionServiceId} not found.");
        if (!InstitutionCompatibilityPolicy.IsAmbulanceInstitution(instSvc.Institution.InstitutionType.TypeName))
            throw new DomainValidationException("Ambulance incidents can only be registered for ambulance institutions.");
        if (!InstitutionCompatibilityPolicy.IsAmbulanceService(instSvc.ServiceType.ServiceName, instSvc.ServiceType.ServiceCategory ?? ""))
            throw new DomainValidationException("The selected service is not an ambulance service.");
        var entity = new AmbulanceIncident
        {
            InstitutionServiceId = request.InstitutionServiceId,
            IncidentDate = request.IncidentDate, IncidentType = request.IncidentType,
            ResponseTimeMinutes = request.ResponseTimeMinutes, IncidentStatus = request.IncidentStatus
        };
        _db.AmbulanceIncidents.Add(entity);
        await _db.SaveChangesAsync(ct);
        return await GetIncidentDtoAsync(entity.IncidentId, ct);
    }

    public async Task<AmbulanceIncidentDto> UpdateIncidentAsync(int incidentId, UpdateAmbulanceIncidentRequest request, CancellationToken ct = default)
    {
        if (!DomainStatuses.AmbulanceIncident.Allowed.Contains(request.IncidentStatus))
            throw new DomainValidationException($"Invalid incident status '{request.IncidentStatus}'.");
        if (request.ResponseTimeMinutes.HasValue && request.ResponseTimeMinutes.Value < 0)
            throw new DomainValidationException("Response time cannot be negative.");
        var entity = await _db.AmbulanceIncidents.FindAsync(new object[] { incidentId }, ct)
                     ?? throw new NotFoundException($"Ambulance incident {incidentId} not found.");
        entity.IncidentDate = request.IncidentDate;
        entity.IncidentType = request.IncidentType;
        entity.ResponseTimeMinutes = request.ResponseTimeMinutes;
        entity.IncidentStatus = request.IncidentStatus;
        await _db.SaveChangesAsync(ct);
        return await GetIncidentDtoAsync(incidentId, ct);
    }

    public async Task DeleteIncidentAsync(int incidentId, CancellationToken ct = default)
    {
        var entity = await _db.AmbulanceIncidents.FindAsync(new object[] { incidentId }, ct)
                     ?? throw new NotFoundException($"Ambulance incident {incidentId} not found.");
        _db.AmbulanceIncidents.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<AmbulanceAnalyticsDto> GetAnalyticsAsync(AmbulanceFilterQuery query, CancellationToken ct = default)
    {
        var q = _db.AmbulanceIncidents
            .AsNoTracking()
            .Include(i => i.InstitutionService).ThenInclude(isvc => isvc.Institution)
                .ThenInclude(inst => inst.Area).ThenInclude(a => a.Governorate)
            .AsQueryable();
        if (query.GovernorateId.HasValue) q = q.Where(i => i.InstitutionService.Institution.Area.GovernorateId == query.GovernorateId.Value);
        if (query.InstitutionId.HasValue) q = q.Where(i => i.InstitutionService.InstitutionId == query.InstitutionId.Value);
        if (query.StartDate.HasValue) q = q.Where(i => i.IncidentDate >= query.StartDate.Value);
        if (query.EndDate.HasValue) q = q.Where(i => i.IncidentDate <= query.EndDate.Value);
        var incidents = await q.ToListAsync(ct);
        var total = incidents.Count;
        var completed = incidents.Count(i => i.IncidentStatus == DomainStatuses.AmbulanceIncident.Completed);
        var cancelled = incidents.Count(i => i.IncidentStatus == DomainStatuses.AmbulanceIncident.Cancelled);
        var unable = incidents.Count(i => i.IncidentStatus == DomainStatuses.AmbulanceIncident.UnableToRespond);
        var (avgResp, minResp, maxResp, validCount) = AnalyticsCalculator.ComputeAmbulanceResponseStats(
            incidents.Select(i => (i.IncidentStatus, i.ResponseTimeMinutes)));

        var byType = incidents.GroupBy(i => i.IncidentType)
            .Select(g =>
            {
                var gc = g.Count(i => i.IncidentStatus == DomainStatuses.AmbulanceIncident.Completed);
                var (gavg, _, _, _) = AnalyticsCalculator.ComputeAmbulanceResponseStats(g.Select(i => (i.IncidentStatus, i.ResponseTimeMinutes)));
                return new IncidentTypeDistributionDto(g.Key, g.Count(), gc, gavg);
            }).OrderByDescending(x => x.Count).ToList();

        var byCenter = incidents.GroupBy(i => new { i.InstitutionService.InstitutionId, i.InstitutionService.Institution.InstitutionName, i.InstitutionService.Institution.Area.GovernorateId, GovName = i.InstitutionService.Institution.Area.Governorate.GovernorateName })
            .Select(g =>
            {
                var gc = g.Count(i => i.IncidentStatus == DomainStatuses.AmbulanceIncident.Completed);
                var gcan = g.Count(i => i.IncidentStatus == DomainStatuses.AmbulanceIncident.Cancelled);
                var guna = g.Count(i => i.IncidentStatus == DomainStatuses.AmbulanceIncident.UnableToRespond);
                var (gavg, gmin, gmax, gvc) = AnalyticsCalculator.ComputeAmbulanceResponseStats(g.Select(i => (i.IncidentStatus, i.ResponseTimeMinutes)));
                return new AmbulanceCenterSummaryDto(g.Key.InstitutionId, g.Key.InstitutionName, g.Key.GovernorateId, g.Key.GovName,
                    g.Count(), gc, gcan, guna, gvc, gavg, gmin, gmax,
                    AnalyticsCalculator.SafePercentage(gc, g.Count()));
            }).OrderByDescending(x => x.TotalIncidents).ToList();

        var byGov = incidents.GroupBy(i => new { i.InstitutionService.Institution.Area.GovernorateId, GovName = i.InstitutionService.Institution.Area.Governorate.GovernorateName })
            .Select(g =>
            {
                var gc = g.Count(i => i.IncidentStatus == DomainStatuses.AmbulanceIncident.Completed);
                var gcan = g.Count(i => i.IncidentStatus == DomainStatuses.AmbulanceIncident.Cancelled);
                var guna = g.Count(i => i.IncidentStatus == DomainStatuses.AmbulanceIncident.UnableToRespond);
                var (gavg, gmin, gmax, gvc) = AnalyticsCalculator.ComputeAmbulanceResponseStats(g.Select(i => (i.IncidentStatus, i.ResponseTimeMinutes)));
                var cCount = g.Select(i => i.InstitutionService.InstitutionId).Distinct().Count();
                return new GovernorateAmbulanceSummaryDto(g.Key.GovernorateId, g.Key.GovName, cCount, g.Count(), gc, gcan, guna, gvc, gavg, gmin, gmax,
                    AnalyticsCalculator.SafePercentage(gc, g.Count()));
            }).OrderByDescending(x => x.TotalIncidents).ToList();

        var trends = incidents.GroupBy(i => new { i.IncidentDate.Year, i.IncidentDate.Month })
            .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
            .Select(g =>
            {
                var gc = g.Count(i => i.IncidentStatus == DomainStatuses.AmbulanceIncident.Completed);
                var gcan = g.Count(i => i.IncidentStatus == DomainStatuses.AmbulanceIncident.Cancelled);
                var guna = g.Count(i => i.IncidentStatus == DomainStatuses.AmbulanceIncident.UnableToRespond);
                var (gavg, _, _, _) = AnalyticsCalculator.ComputeAmbulanceResponseStats(g.Select(i => (i.IncidentStatus, i.ResponseTimeMinutes)));
                return new AmbulanceTrendPointDto($"{g.Key.Year}-{g.Key.Month:D2}", g.Count(), gc, gcan, guna, gavg);
            }).ToList();

        return new AmbulanceAnalyticsDto(total, completed, cancelled, unable, validCount, avgResp, minResp, maxResp,
            AnalyticsCalculator.SafePercentage(completed, total), byType, byCenter, byGov, trends);
    }

    private static AmbulanceIncidentDto MapDto(AmbulanceIncident i) => new(
        i.IncidentId, i.IncidentDate, i.IncidentType, i.ResponseTimeMinutes, i.IncidentStatus,
        i.InstitutionServiceId, i.InstitutionService.InstitutionId,
        i.InstitutionService.Institution.InstitutionName,
        i.InstitutionService.Institution.Area.GovernorateId,
        i.InstitutionService.Institution.Area.Governorate.GovernorateName,
        i.InstitutionService.ServiceTypeId, i.InstitutionService.ServiceType.ServiceName);

    private async Task<AmbulanceIncidentDto> GetIncidentDtoAsync(int id, CancellationToken ct)
    {
        var i = await _db.AmbulanceIncidents
            .Include(i => i.InstitutionService).ThenInclude(isvc => isvc.Institution)
                .ThenInclude(inst => inst.Area).ThenInclude(a => a.Governorate)
            .Include(i => i.InstitutionService).ThenInclude(isvc => isvc.ServiceType)
            .FirstAsync(i => i.IncidentId == id, ct);
        return MapDto(i);
    }
}

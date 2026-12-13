using GovBalance.Application.Common;
using GovBalance.Application.DTOs.Geography;
using GovBalance.Application.Interfaces;
using GovBalance.Application.Services;
using GovBalance.Domain.Constants;
using GovBalance.Domain.Entities;
using GovBalance.Domain.Exceptions;
using GovBalance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GovBalance.Infrastructure.Services;

public class GeographyService : IGeographyService
{
    private readonly GovBalanceDbContext _db;
    public GeographyService(GovBalanceDbContext db) => _db = db;

    public async Task<PagedResult<GovernorateDto>> GetGovernoratesAsync(PaginationQuery query, CancellationToken ct = default)
    {
        var q = _db.Governorates.Include(g => g.Areas).ThenInclude(a => a.Institutions)
            .Include(g => g.Populations).AsQueryable();
        if (!string.IsNullOrWhiteSpace(query.Search))
            q = q.Where(g => g.GovernorateName.Contains(query.Search));
        var total = await q.CountAsync(ct);
        var items = await q.OrderBy(g => g.GovernorateName)
            .Skip((query.PageNumber - 1) * query.PageSize).Take(query.PageSize)
            .ToListAsync(ct);
        var dtos = items.Select(g =>
        {
            var latestPop = g.Populations.OrderByDescending(p => p.PopulationYear).FirstOrDefault();
            return new GovernorateDto(g.GovernorateId, g.GovernorateName, g.Areas.Count,
                g.Areas.Sum(a => a.Institutions.Count), latestPop?.PopulationYear, latestPop?.PopulationCount);
        }).ToList();
        return new PagedResult<GovernorateDto> { Items = dtos, TotalCount = total, PageNumber = query.PageNumber, PageSize = query.PageSize };
    }

    public async Task<GovernorateDetailDto> GetGovernorateByIdAsync(int governorateId, CancellationToken ct = default)
    {
        var g = await _db.Governorates
            .Include(g => g.Areas).ThenInclude(a => a.Institutions)
                .ThenInclude(i => i.InstitutionType)
            .Include(g => g.Areas).ThenInclude(a => a.Institutions)
                .ThenInclude(i => i.InstitutionServices).ThenInclude(s => s.ServiceType)
            .Include(g => g.Areas).ThenInclude(a => a.Institutions)
                .ThenInclude(i => i.InstitutionServices).ThenInclude(s => s.Surgeries).ThenInclude(s => s.SurgeryOutcome)
            .Include(g => g.Areas).ThenInclude(a => a.Institutions)
                .ThenInclude(i => i.InstitutionServices).ThenInclude(s => s.AmbulanceIncidents)
            .Include(g => g.Areas).ThenInclude(a => a.Institutions)
                .ThenInclude(i => i.InstitutionServices).ThenInclude(s => s.PoliceReports)
            .Include(g => g.Areas).ThenInclude(a => a.Institutions)
                .ThenInclude(i => i.Students).ThenInclude(s => s.StudentResults)
            .Include(g => g.Populations)
            .FirstOrDefaultAsync(g => g.GovernorateId == governorateId, ct)
            ?? throw new NotFoundException($"Governorate {governorateId} not found.");

        var latestPop = g.Populations.OrderByDescending(p => p.PopulationYear).FirstOrDefault();
        var allInst = g.Areas.SelectMany(a => a.Institutions).ToList();
        var allSvc = allInst.SelectMany(i => i.InstitutionServices).ToList();
        var totalInst = allInst.Count;
        var totalSvc = allSvc.Count;

        // Surgery analytics
        var surgeries = allSvc.SelectMany(s => s.Surgeries).ToList();
        var successful = surgeries.Count(s => DomainStatuses.SurgeryOutcome.IsClassified(s.SurgeryOutcome.OutcomeName)
            && s.SurgeryOutcome.OutcomeName.Equals("Successful", StringComparison.OrdinalIgnoreCase));
        var unsuccessful = surgeries.Count(s => DomainStatuses.SurgeryOutcome.IsClassified(s.SurgeryOutcome.OutcomeName)
            && s.SurgeryOutcome.OutcomeName.Equals("Unsuccessful", StringComparison.OrdinalIgnoreCase));
        var (surgSuccessRate, _, _) = AnalyticsCalculator.ComputeSurgicalRates(successful, unsuccessful);

        // Ambulance analytics
        var ambData = allSvc.SelectMany(s => s.AmbulanceIncidents).Select(a => (a.IncidentStatus, a.ResponseTimeMinutes));
        var (avgResp, _, _, _) = AnalyticsCalculator.ComputeAmbulanceResponseStats(ambData);

        // Education analytics
        var results = allInst.SelectMany(i => i.Students).SelectMany(s => s.StudentResults).ToList();
        var passed = results.Count(r => r.ResultStatus == DomainStatuses.StudentResult.Pass);
        var eduPass = AnalyticsCalculator.SafePercentage(passed, results.Count);

        // Police analytics
        var policeReports = allSvc.SelectMany(s => s.PoliceReports).ToList();
        var resolved = policeReports.Count(r => r.ReportStatus == DomainStatuses.PoliceReport.Resolved);
        var policeRes = AnalyticsCalculator.SafePercentage(resolved, policeReports.Count);

        // Institution type breakdown
        var byType = allInst.GroupBy(i => new { i.InstitutionTypeId, i.InstitutionType.TypeName })
            .Select(gg => new GovernorateTypeCountDto(gg.Key.InstitutionTypeId, gg.Key.TypeName, gg.Count()))
            .OrderBy(x => x.TypeName).ToList();

        // Service availability
        var svcAvail = allSvc.GroupBy(s => new { s.ServiceTypeId, s.ServiceType.ServiceName, s.ServiceType.ServiceCategory })
            .Select(gg => new GovernorateServiceAvailabilityDto(gg.Key.ServiceTypeId, gg.Key.ServiceName, gg.Key.ServiceCategory ?? "", gg.Count()))
            .OrderBy(x => x.ServiceName).ToList();

        var popHistory = g.Populations.OrderBy(p => p.PopulationYear)
            .Select(p => new GovernoratePopulationDto(g.GovernorateId, g.GovernorateName, p.PopulationYear, p.PopulationCount))
            .ToList();
        var areas = g.Areas.OrderBy(a => a.AreaName)
            .Select(a => new AreaDto(a.AreaId, a.AreaName, g.GovernorateId, g.GovernorateName, a.Institutions.Count))
            .ToList();

        return new GovernorateDetailDto(
            g.GovernorateId, g.GovernorateName,
            latestPop?.PopulationYear, latestPop?.PopulationCount,
            popHistory, areas, byType, svcAvail,
            totalInst, totalSvc,
            AnalyticsCalculator.Per100k(totalInst, latestPop?.PopulationCount),
            surgSuccessRate, eduPass, policeRes, avgResp);
    }

    public async Task<GovernorateDto> CreateGovernorateAsync(CreateGovernorateRequest request, CancellationToken ct = default)
    {
        if (await _db.Governorates.AnyAsync(g => g.GovernorateName == request.GovernorateName, ct))
            throw new ConflictException($"Governorate '{request.GovernorateName}' already exists.");
        var entity = new Governorate { GovernorateName = request.GovernorateName };
        _db.Governorates.Add(entity);
        await _db.SaveChangesAsync(ct);
        return new GovernorateDto(entity.GovernorateId, entity.GovernorateName, 0, 0, null, null);
    }

    public async Task<GovernorateDto> UpdateGovernorateAsync(int governorateId, UpdateGovernorateRequest request, CancellationToken ct = default)
    {
        var entity = await _db.Governorates.Include(g => g.Areas).ThenInclude(a => a.Institutions)
            .Include(g => g.Populations).FirstOrDefaultAsync(g => g.GovernorateId == governorateId, ct)
            ?? throw new NotFoundException($"Governorate {governorateId} not found.");
        if (await _db.Governorates.AnyAsync(g => g.GovernorateName == request.GovernorateName && g.GovernorateId != governorateId, ct))
            throw new ConflictException($"Name '{request.GovernorateName}' already in use.");
        entity.GovernorateName = request.GovernorateName;
        await _db.SaveChangesAsync(ct);
        var latestPop = entity.Populations.OrderByDescending(p => p.PopulationYear).FirstOrDefault();
        return new GovernorateDto(entity.GovernorateId, entity.GovernorateName, entity.Areas.Count,
            entity.Areas.Sum(a => a.Institutions.Count), latestPop?.PopulationYear, latestPop?.PopulationCount);
    }

    public async Task<IReadOnlyList<GovernoratePopulationDto>> GetPopulationsAsync(int governorateId, CancellationToken ct = default)
    {
        if (!await _db.Governorates.AnyAsync(g => g.GovernorateId == governorateId, ct))
            throw new NotFoundException($"Governorate {governorateId} not found.");
        var gov = await _db.Governorates.Include(g => g.Populations)
            .FirstAsync(g => g.GovernorateId == governorateId, ct);
        return gov.Populations.OrderBy(p => p.PopulationYear)
            .Select(p => new GovernoratePopulationDto(governorateId, gov.GovernorateName, p.PopulationYear, p.PopulationCount))
            .ToList();
    }

    public async Task<GovernoratePopulationDto> UpsertPopulationAsync(UpsertGovernoratePopulationRequest request, CancellationToken ct = default)
    {
        if (request.PopulationCount < 0) throw new DomainValidationException("Population count cannot be negative.");
        var gov = await _db.Governorates.Include(g => g.Populations)
            .FirstOrDefaultAsync(g => g.GovernorateId == request.GovernorateId, ct)
            ?? throw new NotFoundException($"Governorate {request.GovernorateId} not found.");
        var existing = gov.Populations.FirstOrDefault(p => p.PopulationYear == request.PopulationYear);
        if (existing == null)
        {
            var newPop = new GovernoratePopulation { GovernorateId = request.GovernorateId, PopulationYear = request.PopulationYear, PopulationCount = request.PopulationCount };
            _db.GovernoratePopulations.Add(newPop);
        }
        else existing.PopulationCount = request.PopulationCount;
        await _db.SaveChangesAsync(ct);
        return new GovernoratePopulationDto(request.GovernorateId, gov.GovernorateName, request.PopulationYear, request.PopulationCount);
    }

    public async Task<PagedResult<AreaDto>> GetAreasAsync(PaginationQuery query, int? governorateId, CancellationToken ct = default)
    {
        var q = _db.Areas.Include(a => a.Governorate).Include(a => a.Institutions).AsQueryable();
        if (governorateId.HasValue) q = q.Where(a => a.GovernorateId == governorateId.Value);
        if (!string.IsNullOrWhiteSpace(query.Search))
            q = q.Where(a => a.AreaName.Contains(query.Search) || a.Governorate.GovernorateName.Contains(query.Search));
        var total = await q.CountAsync(ct);
        var items = await q.OrderBy(a => a.AreaName).Skip((query.PageNumber - 1) * query.PageSize).Take(query.PageSize).ToListAsync(ct);
        var dtos = items.Select(a => new AreaDto(a.AreaId, a.AreaName, a.GovernorateId, a.Governorate.GovernorateName, a.Institutions.Count)).ToList();
        return new PagedResult<AreaDto> { Items = dtos, TotalCount = total, PageNumber = query.PageNumber, PageSize = query.PageSize };
    }

    public async Task<AreaDto> CreateAreaAsync(CreateAreaRequest request, CancellationToken ct = default)
    {
        var gov = await _db.Governorates.FindAsync(new object[] { request.GovernorateId }, ct)
                  ?? throw new NotFoundException($"Governorate {request.GovernorateId} not found.");
        if (await _db.Areas.AnyAsync(a => a.AreaName == request.AreaName && a.GovernorateId == request.GovernorateId, ct))
            throw new ConflictException($"Area '{request.AreaName}' already exists in this governorate.");
        var entity = new Area { AreaName = request.AreaName, GovernorateId = request.GovernorateId };
        _db.Areas.Add(entity);
        await _db.SaveChangesAsync(ct);
        return new AreaDto(entity.AreaId, entity.AreaName, entity.GovernorateId, gov.GovernorateName, 0);
    }

    public async Task<AreaDto> UpdateAreaAsync(int areaId, UpdateAreaRequest request, CancellationToken ct = default)
    {
        var entity = await _db.Areas.Include(a => a.Governorate).Include(a => a.Institutions)
            .FirstOrDefaultAsync(a => a.AreaId == areaId, ct)
            ?? throw new NotFoundException($"Area {areaId} not found.");
        if (!await _db.Governorates.AnyAsync(g => g.GovernorateId == request.GovernorateId, ct))
            throw new NotFoundException($"Governorate {request.GovernorateId} not found.");
        entity.AreaName = request.AreaName;
        await _db.SaveChangesAsync(ct);
        return new AreaDto(entity.AreaId, entity.AreaName, entity.GovernorateId, entity.Governorate.GovernorateName, entity.Institutions.Count);
    }

    public async Task DeleteAreaAsync(int areaId, CancellationToken ct = default)
    {
        var entity = await _db.Areas.Include(a => a.Institutions).FirstOrDefaultAsync(a => a.AreaId == areaId, ct)
                     ?? throw new NotFoundException($"Area {areaId} not found.");
        if (entity.Institutions.Any()) throw new ConflictException("Cannot delete area with existing institutions.");
        _db.Areas.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }
}

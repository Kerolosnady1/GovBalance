using GovBalance.Application.Common;
using GovBalance.Application.DTOs.Healthcare;
using GovBalance.Application.Interfaces;
using GovBalance.Application.Services;
using GovBalance.Domain.Constants;
using GovBalance.Domain.Entities;
using GovBalance.Domain.Exceptions;
using GovBalance.Domain.Policies;
using GovBalance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GovBalance.Infrastructure.Services;

public class HealthcareService : IHealthcareService
{
    private readonly GovBalanceDbContext _db;
    public HealthcareService(GovBalanceDbContext db) => _db = db;

    public async Task<IReadOnlyList<SurgeryTypeDto>> GetSurgeryTypesAsync(CancellationToken ct = default)
    {
        var types = await _db.SurgeryTypes.Include(t => t.Surgeries).OrderBy(t => t.SurgeryTypeName).ToListAsync(ct);
        return types.Select(t => new SurgeryTypeDto(t.SurgeryTypeId, t.SurgeryTypeName, t.Surgeries.Count)).ToList();
    }

    public async Task<SurgeryTypeDto> CreateSurgeryTypeAsync(CreateSurgeryTypeRequest request, CancellationToken ct = default)
    {
        if (await _db.SurgeryTypes.AnyAsync(t => t.SurgeryTypeName == request.SurgeryTypeName, ct))
            throw new ConflictException($"Surgery type '{request.SurgeryTypeName}' already exists.");
        var entity = new SurgeryType { SurgeryTypeName = request.SurgeryTypeName };
        _db.SurgeryTypes.Add(entity);
        await _db.SaveChangesAsync(ct);
        return new SurgeryTypeDto(entity.SurgeryTypeId, entity.SurgeryTypeName, 0);
    }

    public async Task<IReadOnlyList<SurgeryOutcomeDto>> GetSurgeryOutcomesAsync(CancellationToken ct = default)
    {
        var outcomes = await _db.SurgeryOutcomes.OrderBy(o => o.OutcomeName).ToListAsync(ct);
        return outcomes.Select(o => new SurgeryOutcomeDto(o.OutcomeId, o.OutcomeName, o.Description,
            DomainStatuses.SurgeryOutcome.IsClassified(o.OutcomeName))).ToList();
    }

    public async Task<SurgeryOutcomeDto> CreateSurgeryOutcomeAsync(CreateSurgeryOutcomeRequest request, CancellationToken ct = default)
    {
        if (await _db.SurgeryOutcomes.AnyAsync(o => o.OutcomeName == request.OutcomeName, ct))
            throw new ConflictException($"Outcome '{request.OutcomeName}' already exists.");
        var entity = new SurgeryOutcome { OutcomeName = request.OutcomeName, Description = request.Description };
        _db.SurgeryOutcomes.Add(entity);
        await _db.SaveChangesAsync(ct);
        return new SurgeryOutcomeDto(entity.OutcomeId, entity.OutcomeName, entity.Description,
            DomainStatuses.SurgeryOutcome.IsClassified(entity.OutcomeName));
    }

    public async Task<PagedResult<SurgeryDto>> GetSurgeriesAsync(SurgeryFilterQuery query, CancellationToken ct = default)
    {
        var q = _db.Surgeries
            .Include(s => s.InstitutionService).ThenInclude(isvc => isvc.Institution)
                .ThenInclude(i => i.Area).ThenInclude(a => a.Governorate)
            .Include(s => s.InstitutionService).ThenInclude(isvc => isvc.ServiceType)
            .Include(s => s.SurgeryType)
            .Include(s => s.SurgeryOutcome)
            .AsQueryable();
        if (query.GovernorateId.HasValue)
            q = q.Where(s => s.InstitutionService.Institution.Area.GovernorateId == query.GovernorateId.Value);
        if (query.InstitutionId.HasValue)
            q = q.Where(s => s.InstitutionService.InstitutionId == query.InstitutionId.Value);
        if (query.SurgeryTypeId.HasValue) q = q.Where(s => s.SurgeryTypeId == query.SurgeryTypeId.Value);
        if (query.OutcomeId.HasValue) q = q.Where(s => s.OutcomeId == query.OutcomeId.Value);
        if (query.StartDate.HasValue) q = q.Where(s => s.SurgeryDate >= query.StartDate.Value);
        if (query.EndDate.HasValue) q = q.Where(s => s.SurgeryDate <= query.EndDate.Value);
        var total = await q.CountAsync(ct);
        var items = await q.OrderByDescending(s => s.SurgeryDate)
            .Skip((query.PageNumber - 1) * query.PageSize).Take(query.PageSize).ToListAsync(ct);
        var dtos = items.Select(s => new SurgeryDto(
            s.SurgeryId, s.SurgeryDate,
            s.InstitutionServiceId, s.InstitutionService.InstitutionId,
            s.InstitutionService.Institution.InstitutionName,
            s.InstitutionService.Institution.Area.GovernorateId,
            s.InstitutionService.Institution.Area.Governorate.GovernorateName,
            s.InstitutionService.ServiceTypeId, s.InstitutionService.ServiceType.ServiceName,
            s.SurgeryTypeId, s.SurgeryType.SurgeryTypeName,
            s.OutcomeId, s.SurgeryOutcome.OutcomeName,
            DomainStatuses.SurgeryOutcome.IsClassified(s.SurgeryOutcome.OutcomeName))).ToList();
        return new PagedResult<SurgeryDto> { Items = dtos, TotalCount = total, PageNumber = query.PageNumber, PageSize = query.PageSize };
    }

    public async Task<SurgeryDto> CreateSurgeryAsync(CreateSurgeryRequest request, CancellationToken ct = default)
    {
        var instSvc = await _db.InstitutionServices
            .Include(s => s.Institution).ThenInclude(i => i.InstitutionType)
            .Include(s => s.ServiceType)
            .FirstOrDefaultAsync(s => s.InstitutionServiceId == request.InstitutionServiceId, ct)
            ?? throw new NotFoundException($"Institution service {request.InstitutionServiceId} not found.");
        if (!InstitutionCompatibilityPolicy.IsHealthcareInstitution(instSvc.Institution.InstitutionType.TypeName))
            throw new DomainValidationException("Surgeries can only be registered for healthcare institutions.");
        if (!InstitutionCompatibilityPolicy.IsSurgicalService(instSvc.ServiceType.ServiceName, instSvc.ServiceType.ServiceCategory ?? ""))
            throw new DomainValidationException("The selected service is not a surgical service.");
        if (!await _db.SurgeryTypes.AnyAsync(t => t.SurgeryTypeId == request.SurgeryTypeId, ct))
            throw new NotFoundException($"Surgery type {request.SurgeryTypeId} not found.");
        if (!await _db.SurgeryOutcomes.AnyAsync(o => o.OutcomeId == request.OutcomeId, ct))
            throw new NotFoundException($"Surgery outcome {request.OutcomeId} not found.");
        var entity = new Surgery
        {
            InstitutionServiceId = request.InstitutionServiceId,
            SurgeryTypeId = request.SurgeryTypeId, OutcomeId = request.OutcomeId, SurgeryDate = request.SurgeryDate
        };
        _db.Surgeries.Add(entity);
        await _db.SaveChangesAsync(ct);
        return await GetSurgeryDtoAsync(entity.SurgeryId, ct);
    }

    public async Task<SurgeryDto> UpdateSurgeryAsync(int surgeryId, UpdateSurgeryRequest request, CancellationToken ct = default)
    {
        var entity = await _db.Surgeries.FindAsync(new object[] { surgeryId }, ct)
                     ?? throw new NotFoundException($"Surgery {surgeryId} not found.");
        entity.SurgeryDate = request.SurgeryDate;
        entity.SurgeryTypeId = request.SurgeryTypeId;
        entity.OutcomeId = request.OutcomeId;
        await _db.SaveChangesAsync(ct);
        return await GetSurgeryDtoAsync(surgeryId, ct);
    }

    public async Task DeleteSurgeryAsync(int surgeryId, CancellationToken ct = default)
    {
        var entity = await _db.Surgeries.FindAsync(new object[] { surgeryId }, ct)
                     ?? throw new NotFoundException($"Surgery {surgeryId} not found.");
        _db.Surgeries.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<HealthcareAnalyticsDto> GetAnalyticsAsync(SurgeryFilterQuery query, CancellationToken ct = default)
    {
        var q = _db.Surgeries
            .Include(s => s.InstitutionService).ThenInclude(isvc => isvc.Institution)
                .ThenInclude(i => i.Area).ThenInclude(a => a.Governorate)
            .Include(s => s.InstitutionService).ThenInclude(isvc => isvc.ServiceType)
            .Include(s => s.SurgeryType).Include(s => s.SurgeryOutcome)
            .AsQueryable();
        if (query.GovernorateId.HasValue)
            q = q.Where(s => s.InstitutionService.Institution.Area.GovernorateId == query.GovernorateId.Value);
        if (query.InstitutionId.HasValue)
            q = q.Where(s => s.InstitutionService.InstitutionId == query.InstitutionId.Value);
        if (query.SurgeryTypeId.HasValue) q = q.Where(s => s.SurgeryTypeId == query.SurgeryTypeId.Value);
        if (query.OutcomeId.HasValue) q = q.Where(s => s.OutcomeId == query.OutcomeId.Value);
        if (query.StartDate.HasValue) q = q.Where(s => s.SurgeryDate >= query.StartDate.Value);
        if (query.EndDate.HasValue) q = q.Where(s => s.SurgeryDate <= query.EndDate.Value);

        var surgeries = await q.ToListAsync(ct);
        var total = surgeries.Count;
        var successful = surgeries.Count(s => s.SurgeryOutcome.OutcomeName.Equals("Successful", StringComparison.OrdinalIgnoreCase));
        var unsuccessful = surgeries.Count(s => s.SurgeryOutcome.OutcomeName.Equals("Unsuccessful", StringComparison.OrdinalIgnoreCase));
        var unknown = total - successful - unsuccessful;
        var (successRate, failureRate, classified) = AnalyticsCalculator.ComputeSurgicalRates(successful, unsuccessful);

        // By hospital
        var byHospital = surgeries.GroupBy(s => new { s.InstitutionService.InstitutionId, s.InstitutionService.Institution.InstitutionName, s.InstitutionService.Institution.Area.GovernorateId, GovName = s.InstitutionService.Institution.Area.Governorate.GovernorateName })
            .Select(g =>
            {
                var gs = g.Count(s => s.SurgeryOutcome.OutcomeName.Equals("Successful", StringComparison.OrdinalIgnoreCase));
                var gu = g.Count(s => s.SurgeryOutcome.OutcomeName.Equals("Unsuccessful", StringComparison.OrdinalIgnoreCase));
                var (sr, fr, gc) = AnalyticsCalculator.ComputeSurgicalRates(gs, gu);
                return new HospitalSurgerySummaryDto(g.Key.InstitutionId, g.Key.InstitutionName, g.Key.GovernorateId, g.Key.GovName, g.Count(), gs, gu, g.Count() - gs - gu, gc, sr, fr);
            }).OrderByDescending(x => x.TotalSurgeries).ToList();

        // By governorate
        var byGov = surgeries.GroupBy(s => new { s.InstitutionService.Institution.Area.GovernorateId, GovName = s.InstitutionService.Institution.Area.Governorate.GovernorateName })
            .Select(g =>
            {
                var gs = g.Count(s => s.SurgeryOutcome.OutcomeName.Equals("Successful", StringComparison.OrdinalIgnoreCase));
                var gu = g.Count(s => s.SurgeryOutcome.OutcomeName.Equals("Unsuccessful", StringComparison.OrdinalIgnoreCase));
                var (sr, fr, gc) = AnalyticsCalculator.ComputeSurgicalRates(gs, gu);
                var hCount = g.Select(s => s.InstitutionService.InstitutionId).Distinct().Count();
                return new GovernorateSurgerySummaryDto(g.Key.GovernorateId, g.Key.GovName, hCount, g.Count(), gs, gu, g.Count() - gs - gu, gc, sr, fr);
            }).OrderByDescending(x => x.TotalSurgeries).ToList();

        // By surgery type
        var byType = surgeries.GroupBy(s => new { s.SurgeryTypeId, s.SurgeryType.SurgeryTypeName })
            .Select(g =>
            {
                var gs = g.Count(s => s.SurgeryOutcome.OutcomeName.Equals("Successful", StringComparison.OrdinalIgnoreCase));
                var gu = g.Count(s => s.SurgeryOutcome.OutcomeName.Equals("Unsuccessful", StringComparison.OrdinalIgnoreCase));
                var (sr, _, _) = AnalyticsCalculator.ComputeSurgicalRates(gs, gu);
                return new SurgeryTypeDistributionDto(g.Key.SurgeryTypeId, g.Key.SurgeryTypeName, g.Count(), gs, gu, sr);
            }).OrderByDescending(x => x.Count).ToList();

        // Monthly trends
        var trends = surgeries.GroupBy(s => new { s.SurgeryDate.Year, s.SurgeryDate.Month })
            .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
            .Select(g =>
            {
                var gs = g.Count(s => s.SurgeryOutcome.OutcomeName.Equals("Successful", StringComparison.OrdinalIgnoreCase));
                var gu = g.Count(s => s.SurgeryOutcome.OutcomeName.Equals("Unsuccessful", StringComparison.OrdinalIgnoreCase));
                var (sr, _, _) = AnalyticsCalculator.ComputeSurgicalRates(gs, gu);
                return new SurgeryTrendPointDto($"{g.Key.Year}-{g.Key.Month:D2}", g.Count(), gs, gu, g.Count() - gs - gu, sr);
            }).ToList();

        return new HealthcareAnalyticsDto(total, successful, unsuccessful, unknown, classified, successRate, failureRate, byHospital, byGov, byType, trends);
    }

    private async Task<SurgeryDto> GetSurgeryDtoAsync(int surgeryId, CancellationToken ct)
    {
        var s = await _db.Surgeries
            .Include(s => s.InstitutionService).ThenInclude(isvc => isvc.Institution)
                .ThenInclude(i => i.Area).ThenInclude(a => a.Governorate)
            .Include(s => s.InstitutionService).ThenInclude(isvc => isvc.ServiceType)
            .Include(s => s.SurgeryType).Include(s => s.SurgeryOutcome)
            .FirstAsync(s => s.SurgeryId == surgeryId, ct);
        return new SurgeryDto(s.SurgeryId, s.SurgeryDate,
            s.InstitutionServiceId, s.InstitutionService.InstitutionId,
            s.InstitutionService.Institution.InstitutionName,
            s.InstitutionService.Institution.Area.GovernorateId,
            s.InstitutionService.Institution.Area.Governorate.GovernorateName,
            s.InstitutionService.ServiceTypeId, s.InstitutionService.ServiceType.ServiceName,
            s.SurgeryTypeId, s.SurgeryType.SurgeryTypeName,
            s.OutcomeId, s.SurgeryOutcome.OutcomeName,
            DomainStatuses.SurgeryOutcome.IsClassified(s.SurgeryOutcome.OutcomeName));
    }
}

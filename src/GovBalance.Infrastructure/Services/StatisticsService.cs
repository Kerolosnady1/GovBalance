using GovBalance.Application.Common;
using GovBalance.Application.DTOs.Statistics;
using GovBalance.Application.Interfaces;
using GovBalance.Domain.Entities;
using GovBalance.Domain.Exceptions;
using GovBalance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GovBalance.Infrastructure.Services;

public class StatisticsService : IStatisticsService
{
    private readonly GovBalanceDbContext _db;
    public StatisticsService(GovBalanceDbContext db) => _db = db;

    public async Task<IReadOnlyList<PerformanceMetricDto>> GetMetricsAsync(CancellationToken ct = default)
    {
        var metrics = await _db.PerformanceMetrics.Include(m => m.StatisticalRecords).OrderBy(m => m.MetricName).ToListAsync(ct);
        return metrics.Select(m => new PerformanceMetricDto(m.MetricId, m.MetricName, m.Description, m.UnitOfMeasure, m.StatisticalRecords.Count)).ToList();
    }

    public async Task<PerformanceMetricDto> CreateMetricAsync(CreatePerformanceMetricRequest request, CancellationToken ct = default)
    {
        if (await _db.PerformanceMetrics.AnyAsync(m => m.MetricName == request.MetricName, ct))
            throw new ConflictException($"Performance metric '{request.MetricName}' already exists.");
        var entity = new PerformanceMetric { MetricName = request.MetricName, Description = request.Description, UnitOfMeasure = request.UnitOfMeasure };
        _db.PerformanceMetrics.Add(entity);
        await _db.SaveChangesAsync(ct);
        return new PerformanceMetricDto(entity.MetricId, entity.MetricName, entity.Description, entity.UnitOfMeasure, 0);
    }

    public async Task<PerformanceMetricDto> UpdateMetricAsync(int metricId, UpdatePerformanceMetricRequest request, CancellationToken ct = default)
    {
        var entity = await _db.PerformanceMetrics.Include(m => m.StatisticalRecords).FirstOrDefaultAsync(m => m.MetricId == metricId, ct)
                     ?? throw new NotFoundException($"Performance metric {metricId} not found.");
        entity.MetricName = request.MetricName;
        entity.Description = request.Description;
        entity.UnitOfMeasure = request.UnitOfMeasure;
        await _db.SaveChangesAsync(ct);
        return new PerformanceMetricDto(entity.MetricId, entity.MetricName, entity.Description, entity.UnitOfMeasure, entity.StatisticalRecords.Count);
    }

    public async Task<IReadOnlyList<ReportingPeriodDto>> GetReportingPeriodsAsync(CancellationToken ct = default)
    {
        var periods = await _db.ReportingPeriods.Include(p => p.StatisticalRecords).OrderByDescending(p => p.StartDate).ToListAsync(ct);
        return periods.Select(p => new ReportingPeriodDto(p.PeriodId, p.PeriodName, p.StartDate, p.EndDate, p.StatisticalRecords.Count)).ToList();
    }

    public async Task<ReportingPeriodDto> CreateReportingPeriodAsync(CreateReportingPeriodRequest request, CancellationToken ct = default)
    {
        if (request.EndDate <= request.StartDate) throw new DomainValidationException("End date must be after start date.");
        if (await _db.ReportingPeriods.AnyAsync(p => p.PeriodName == request.PeriodName, ct))
            throw new ConflictException($"Reporting period '{request.PeriodName}' already exists.");
        var entity = new ReportingPeriod { PeriodName = request.PeriodName, StartDate = request.StartDate, EndDate = request.EndDate };
        _db.ReportingPeriods.Add(entity);
        await _db.SaveChangesAsync(ct);
        return new ReportingPeriodDto(entity.PeriodId, entity.PeriodName, entity.StartDate, entity.EndDate, 0);
    }

    public async Task<ReportingPeriodDto> UpdateReportingPeriodAsync(int periodId, UpdateReportingPeriodRequest request, CancellationToken ct = default)
    {
        var entity = await _db.ReportingPeriods.Include(p => p.StatisticalRecords).FirstOrDefaultAsync(p => p.PeriodId == periodId, ct)
                     ?? throw new NotFoundException($"Reporting period {periodId} not found.");
        if (request.EndDate <= request.StartDate) throw new DomainValidationException("End date must be after start date.");
        entity.PeriodName = request.PeriodName;
        entity.StartDate = request.StartDate;
        entity.EndDate = request.EndDate;
        await _db.SaveChangesAsync(ct);
        return new ReportingPeriodDto(entity.PeriodId, entity.PeriodName, entity.StartDate, entity.EndDate, entity.StatisticalRecords.Count);
    }

    public async Task<PagedResult<StatisticalRecordDto>> GetStatisticalRecordsAsync(StatisticalRecordFilterQuery query, CancellationToken ct = default)
    {
        var q = _db.StatisticalRecords
            .Include(r => r.InstitutionService).ThenInclude(isvc => isvc.Institution).ThenInclude(i => i.Area).ThenInclude(a => a.Governorate)
            .Include(r => r.InstitutionService).ThenInclude(isvc => isvc.ServiceType)
            .Include(r => r.PerformanceMetric)
            .Include(r => r.ReportingPeriod)
            .AsQueryable();
        if (query.GovernorateId.HasValue) q = q.Where(r => r.InstitutionService.Institution.Area.GovernorateId == query.GovernorateId.Value);
        if (query.InstitutionId.HasValue) q = q.Where(r => r.InstitutionService.InstitutionId == query.InstitutionId.Value);
        if (query.MetricId.HasValue) q = q.Where(r => r.MetricId == query.MetricId.Value);
        if (query.PeriodId.HasValue) q = q.Where(r => r.PeriodId == query.PeriodId.Value);
        if (query.ServiceTypeId.HasValue) q = q.Where(r => r.InstitutionService.ServiceTypeId == query.ServiceTypeId.Value);
        var total = await q.CountAsync(ct);
        var items = await q.OrderByDescending(r => r.ReportingPeriod.StartDate)
            .Skip((query.PageNumber - 1) * query.PageSize).Take(query.PageSize).ToListAsync(ct);
        var dtos = items.Select(r => new StatisticalRecordDto(r.RecordId, r.MetricValue,
            r.InstitutionServiceId, r.InstitutionService.InstitutionId,
            r.InstitutionService.Institution.InstitutionName,
            r.InstitutionService.Institution.Area.GovernorateId,
            r.InstitutionService.Institution.Area.Governorate.GovernorateName,
            r.InstitutionService.ServiceTypeId, r.InstitutionService.ServiceType.ServiceName,
            r.MetricId, r.PerformanceMetric.MetricName, r.PerformanceMetric.UnitOfMeasure,
            r.PeriodId, r.ReportingPeriod.PeriodName, r.ReportingPeriod.StartDate, r.ReportingPeriod.EndDate)).ToList();
        return new PagedResult<StatisticalRecordDto> { Items = dtos, TotalCount = total, PageNumber = query.PageNumber, PageSize = query.PageSize };
    }

    public async Task<StatisticalRecordDto> CreateStatisticalRecordAsync(CreateStatisticalRecordRequest request, CancellationToken ct = default)
    {
        if (!await _db.InstitutionServices.AnyAsync(s => s.InstitutionServiceId == request.InstitutionServiceId, ct))
            throw new NotFoundException($"Institution service {request.InstitutionServiceId} not found.");
        if (!await _db.PerformanceMetrics.AnyAsync(m => m.MetricId == request.MetricId, ct))
            throw new NotFoundException($"Performance metric {request.MetricId} not found.");
        if (!await _db.ReportingPeriods.AnyAsync(p => p.PeriodId == request.PeriodId, ct))
            throw new NotFoundException($"Reporting period {request.PeriodId} not found.");
        if (await _db.StatisticalRecords.AnyAsync(r =>
            r.InstitutionServiceId == request.InstitutionServiceId &&
            r.MetricId == request.MetricId && r.PeriodId == request.PeriodId, ct))
            throw new ConflictException("A statistical record for this institution service, metric, and period already exists.");
        var entity = new StatisticalRecord
        {
            InstitutionServiceId = request.InstitutionServiceId,
            MetricId = request.MetricId, PeriodId = request.PeriodId, MetricValue = request.MetricValue
        };
        _db.StatisticalRecords.Add(entity);
        await _db.SaveChangesAsync(ct);
        return await GetRecordDtoAsync(entity.RecordId, ct);
    }

    public async Task<StatisticalRecordDto> UpdateStatisticalRecordAsync(int recordId, UpdateStatisticalRecordRequest request, CancellationToken ct = default)
    {
        var entity = await _db.StatisticalRecords.FindAsync(new object[] { recordId }, ct)
                     ?? throw new NotFoundException($"Statistical record {recordId} not found.");
        entity.MetricValue = request.MetricValue;
        await _db.SaveChangesAsync(ct);
        return await GetRecordDtoAsync(recordId, ct);
    }

    public async Task DeleteStatisticalRecordAsync(int recordId, CancellationToken ct = default)
    {
        var entity = await _db.StatisticalRecords.FindAsync(new object[] { recordId }, ct)
                     ?? throw new NotFoundException($"Statistical record {recordId} not found.");
        _db.StatisticalRecords.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }

    private async Task<StatisticalRecordDto> GetRecordDtoAsync(int id, CancellationToken ct)
    {
        var r = await _db.StatisticalRecords
            .Include(r => r.InstitutionService).ThenInclude(isvc => isvc.Institution).ThenInclude(i => i.Area).ThenInclude(a => a.Governorate)
            .Include(r => r.InstitutionService).ThenInclude(isvc => isvc.ServiceType)
            .Include(r => r.PerformanceMetric).Include(r => r.ReportingPeriod)
            .FirstAsync(r => r.RecordId == id, ct);
        return new StatisticalRecordDto(r.RecordId, r.MetricValue,
            r.InstitutionServiceId, r.InstitutionService.InstitutionId,
            r.InstitutionService.Institution.InstitutionName,
            r.InstitutionService.Institution.Area.GovernorateId,
            r.InstitutionService.Institution.Area.Governorate.GovernorateName,
            r.InstitutionService.ServiceTypeId, r.InstitutionService.ServiceType.ServiceName,
            r.MetricId, r.PerformanceMetric.MetricName, r.PerformanceMetric.UnitOfMeasure,
            r.PeriodId, r.ReportingPeriod.PeriodName, r.ReportingPeriod.StartDate, r.ReportingPeriod.EndDate);
    }
}

using GovBalance.Application.Common;
using GovBalance.Application.DTOs.Institutions;
using GovBalance.Application.Interfaces;
using GovBalance.Domain.Constants;
using GovBalance.Domain.Exceptions;
using GovBalance.Domain.Policies;
using GovBalance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using DomainInstitution = GovBalance.Domain.Entities.Institution;
using DomainInstitutionService = GovBalance.Domain.Entities.InstitutionService;
using DomainInstitutionType = GovBalance.Domain.Entities.InstitutionType;
using DomainServiceType = GovBalance.Domain.Entities.ServiceType;

namespace GovBalance.Infrastructure.Services;

public class InstitutionService : IInstitutionService
{
    private readonly GovBalanceDbContext _db;
    public InstitutionService(GovBalanceDbContext db) => _db = db;

    public async Task<IReadOnlyList<InstitutionTypeDto>> GetInstitutionTypesAsync(CancellationToken ct = default)
    {
        var types = await _db.InstitutionTypes
            .AsNoTracking()
            .OrderBy(t => t.TypeName)
            .Select(t => new { t.InstitutionTypeId, t.TypeName, Count = t.Institutions.Count })
            .ToListAsync(ct);
        return types.Select(t => new InstitutionTypeDto(t.InstitutionTypeId, t.TypeName,
            InstitutionCompatibilityPolicy.GetSector(t.TypeName).ToString(), t.Count)).ToList();
    }

    public async Task<InstitutionTypeDto> CreateInstitutionTypeAsync(CreateInstitutionTypeRequest request, CancellationToken ct = default)
    {
        if (await _db.InstitutionTypes.AnyAsync(t => t.TypeName == request.TypeName, ct))
            throw new ConflictException($"Institution type '{request.TypeName}' already exists.");
        var entity = new DomainInstitutionType { TypeName = request.TypeName };
        _db.InstitutionTypes.Add(entity);
        await _db.SaveChangesAsync(ct);
        return new InstitutionTypeDto(entity.InstitutionTypeId, entity.TypeName,
            InstitutionCompatibilityPolicy.GetSector(entity.TypeName).ToString(), 0);
    }

    public async Task<PagedResult<ServiceTypeDto>> GetServiceTypesAsync(PaginationQuery query, string? category, CancellationToken ct = default)
    {
        var q = _db.ServiceTypes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query.Search))
            q = q.Where(s => s.ServiceName.Contains(query.Search) || (s.ServiceCategory != null && s.ServiceCategory.Contains(query.Search)));
        if (!string.IsNullOrWhiteSpace(category))
            q = q.Where(s => s.ServiceCategory == category);
        var total = await q.CountAsync(ct);
        var dtos = await q.OrderBy(s => s.ServiceName)
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(s => new ServiceTypeDto(s.ServiceTypeId, s.ServiceName, s.ServiceCategory ?? "", s.Description, s.InstitutionServices.Count))
            .ToListAsync(ct);
        return new PagedResult<ServiceTypeDto> { Items = dtos, TotalCount = total, PageNumber = query.PageNumber, PageSize = query.PageSize };
    }

    public async Task<ServiceTypeDto> CreateServiceTypeAsync(CreateServiceTypeRequest request, CancellationToken ct = default)
    {
        if (await _db.ServiceTypes.AnyAsync(s => s.ServiceName == request.ServiceName, ct))
            throw new ConflictException($"Service type '{request.ServiceName}' already exists.");
        var entity = new DomainServiceType { ServiceName = request.ServiceName, ServiceCategory = request.ServiceCategory, Description = request.Description };
        _db.ServiceTypes.Add(entity);
        await _db.SaveChangesAsync(ct);
        return new ServiceTypeDto(entity.ServiceTypeId, entity.ServiceName, entity.ServiceCategory ?? "", entity.Description, 0);
    }

    public async Task<ServiceTypeDto> UpdateServiceTypeAsync(int serviceTypeId, UpdateServiceTypeRequest request, CancellationToken ct = default)
    {
        var entity = await _db.ServiceTypes.Include(s => s.InstitutionServices)
            .FirstOrDefaultAsync(s => s.ServiceTypeId == serviceTypeId, ct)
            ?? throw new NotFoundException($"Service type {serviceTypeId} not found.");
        entity.ServiceName = request.ServiceName;
        entity.ServiceCategory = request.ServiceCategory;
        entity.Description = request.Description;
        await _db.SaveChangesAsync(ct);
        return new ServiceTypeDto(entity.ServiceTypeId, entity.ServiceName, entity.ServiceCategory ?? "", entity.Description, entity.InstitutionServices.Count);
    }

    public async Task<IReadOnlyList<InstitutionServiceDto>> GetInstitutionServicesAsync(int? institutionId, int? governorateId, string? category, CancellationToken ct = default)
    {
        var q = _db.InstitutionServices.AsNoTracking();
        if (institutionId.HasValue) q = q.Where(s => s.InstitutionId == institutionId.Value);
        if (governorateId.HasValue) q = q.Where(s => s.Institution.Area.GovernorateId == governorateId.Value);
        if (!string.IsNullOrWhiteSpace(category)) q = q.Where(s => s.ServiceType.ServiceCategory == category);
        return await q
            .OrderBy(s => s.Institution.InstitutionName)
            .ThenBy(s => s.ServiceType.ServiceName)
            .Select(s => new InstitutionServiceDto(
                s.InstitutionServiceId,
                s.InstitutionId,
                s.Institution.InstitutionName,
                s.ServiceTypeId,
                s.ServiceType.ServiceName,
                s.ServiceType.ServiceCategory ?? "",
                s.ServiceType.Description))
            .ToListAsync(ct);
    }

    public async Task<InstitutionServiceDto> AssignServiceAsync(AssignServiceRequest request, CancellationToken ct = default)
    {
        var institution = await _db.Institutions.Include(i => i.InstitutionType)
            .FirstOrDefaultAsync(i => i.InstitutionId == request.InstitutionId, ct)
            ?? throw new NotFoundException($"Institution {request.InstitutionId} not found.");
        var svcType = await _db.ServiceTypes.FindAsync(new object[] { request.ServiceTypeId }, ct)
                      ?? throw new NotFoundException($"Service type {request.ServiceTypeId} not found.");
        if (!InstitutionCompatibilityPolicy.IsServiceCompatible(institution.InstitutionType.TypeName, svcType.ServiceCategory ?? "", svcType.ServiceName))
            throw new DomainValidationException($"Service '{svcType.ServiceName}' is not compatible with '{institution.InstitutionType.TypeName}'.");
        if (await _db.InstitutionServices.AnyAsync(s => s.InstitutionId == request.InstitutionId && s.ServiceTypeId == request.ServiceTypeId, ct))
            throw new ConflictException("Service already assigned to this institution.");
        var entity = new DomainInstitutionService { InstitutionId = request.InstitutionId, ServiceTypeId = request.ServiceTypeId };
        _db.InstitutionServices.Add(entity);
        await _db.SaveChangesAsync(ct);
        return new InstitutionServiceDto(entity.InstitutionServiceId, institution.InstitutionId,
            institution.InstitutionName, svcType.ServiceTypeId, svcType.ServiceName, svcType.ServiceCategory ?? "", svcType.Description);
    }

    public async Task RemoveInstitutionServiceAsync(int institutionServiceId, CancellationToken ct = default)
    {
        var entity = await _db.InstitutionServices.FindAsync(new object[] { institutionServiceId }, ct)
                     ?? throw new NotFoundException($"Institution service {institutionServiceId} not found.");
        _db.InstitutionServices.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<PagedResult<InstitutionDto>> GetInstitutionsAsync(PaginationQuery query, int? governorateId, int? areaId, int? institutionTypeId, CancellationToken ct = default)
    {
        var q = _db.Institutions.AsNoTracking();
        if (governorateId.HasValue) q = q.Where(i => i.Area.GovernorateId == governorateId.Value);
        if (areaId.HasValue) q = q.Where(i => i.AreaId == areaId.Value);
        if (institutionTypeId.HasValue) q = q.Where(i => i.InstitutionTypeId == institutionTypeId.Value);
        if (!string.IsNullOrWhiteSpace(query.Search))
            q = q.Where(i => i.InstitutionName.Contains(query.Search) || i.Address.Contains(query.Search));
        var total = await q.CountAsync(ct);
        var rows = await q.OrderBy(i => i.InstitutionName)
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(i => new
            {
                i.InstitutionId,
                i.InstitutionName,
                i.Address,
                i.EstablishmentDate,
                i.AreaId,
                AreaName = i.Area.AreaName,
                GovernorateId = i.Area.GovernorateId,
                GovernorateName = i.Area.Governorate.GovernorateName,
                i.InstitutionTypeId,
                TypeName = i.InstitutionType.TypeName,
                ServicesCount = i.InstitutionServices.Count
            })
            .ToListAsync(ct);
        var dtos = rows.Select(i => new InstitutionDto(
            i.InstitutionId, i.InstitutionName, i.Address, i.EstablishmentDate,
            i.AreaId, i.AreaName, i.GovernorateId, i.GovernorateName,
            i.InstitutionTypeId, i.TypeName,
            InstitutionCompatibilityPolicy.GetSector(i.TypeName).ToString(),
            i.ServicesCount)).ToList();
        return new PagedResult<InstitutionDto> { Items = dtos, TotalCount = total, PageNumber = query.PageNumber, PageSize = query.PageSize };
    }

    public async Task<InstitutionDetailDto> GetInstitutionByIdAsync(int institutionId, CancellationToken ct = default)
    {
        var i = await _db.Institutions
            .AsNoTracking()
            .Include(i => i.Area).ThenInclude(a => a.Governorate)
            .Include(i => i.InstitutionType)
            .Include(i => i.InstitutionServices).ThenInclude(s => s.ServiceType)
            .Include(i => i.InstitutionServices).ThenInclude(s => s.Surgeries).ThenInclude(s => s.SurgeryOutcome)
            .Include(i => i.InstitutionServices).ThenInclude(s => s.AmbulanceIncidents)
            .Include(i => i.InstitutionServices).ThenInclude(s => s.PoliceReports)
            .Include(i => i.InstitutionServices).ThenInclude(s => s.StatisticalRecords)
            .Include(i => i.Students).ThenInclude(s => s.StudentResults)
            .FirstOrDefaultAsync(x => x.InstitutionId == institutionId, ct)
            ?? throw new NotFoundException($"Institution {institutionId} not found.");

        var allSvc = i.InstitutionServices.ToList();
        var surgeries = allSvc.SelectMany(s => s.Surgeries).ToList();
        var successful = surgeries.Count(s => DomainStatuses.SurgeryOutcome.IsClassified(s.SurgeryOutcome.OutcomeName)
            && s.SurgeryOutcome.OutcomeName.Equals("Successful", StringComparison.OrdinalIgnoreCase));
        var unsuccessful = surgeries.Count(s => DomainStatuses.SurgeryOutcome.IsClassified(s.SurgeryOutcome.OutcomeName)
            && s.SurgeryOutcome.OutcomeName.Equals("Unsuccessful", StringComparison.OrdinalIgnoreCase));
        var (surgSuccessRate, _, _) = Application.Services.AnalyticsCalculator.ComputeSurgicalRates(successful, unsuccessful);

        var ambData = allSvc.SelectMany(s => s.AmbulanceIncidents).Select(a => (a.IncidentStatus, a.ResponseTimeMinutes));
        var (avgResp, _, _, _) = Application.Services.AnalyticsCalculator.ComputeAmbulanceResponseStats(ambData);

        var results = i.Students.SelectMany(s => s.StudentResults).ToList();
        var passed = results.Count(r => r.ResultStatus == DomainStatuses.StudentResult.Pass);
        var eduPass = Application.Services.AnalyticsCalculator.SafePercentage(passed, results.Count);

        var policeReports = allSvc.SelectMany(s => s.PoliceReports).ToList();
        var resolved = policeReports.Count(r => r.ReportStatus == DomainStatuses.PoliceReport.Resolved);
        var policeRes = Application.Services.AnalyticsCalculator.SafePercentage(resolved, policeReports.Count);

        var svcDtos = allSvc.Select(s => new InstitutionServiceDto(s.InstitutionServiceId, i.InstitutionId,
            i.InstitutionName, s.ServiceTypeId, s.ServiceType.ServiceName, s.ServiceType.ServiceCategory ?? "", s.ServiceType.Description)).ToList();

        return new InstitutionDetailDto(
            i.InstitutionId, i.InstitutionName, i.Address, i.EstablishmentDate,
            i.AreaId, i.Area.AreaName, i.Area.GovernorateId, i.Area.Governorate.GovernorateName,
            i.InstitutionTypeId, i.InstitutionType.TypeName,
            InstitutionCompatibilityPolicy.GetSector(i.InstitutionType.TypeName).ToString(),
            svcDtos, surgeries.Count, surgSuccessRate,
            i.Students.Count, eduPass,
            policeReports.Count, policeRes,
            allSvc.SelectMany(s => s.AmbulanceIncidents).Count(), avgResp,
            allSvc.SelectMany(s => s.StatisticalRecords).Count());
    }

    public async Task<InstitutionDto> CreateInstitutionAsync(CreateInstitutionRequest request, CancellationToken ct = default)
    {
        if (!await _db.Areas.AnyAsync(a => a.AreaId == request.AreaId, ct))
            throw new NotFoundException($"Area {request.AreaId} not found.");
        if (!await _db.InstitutionTypes.AnyAsync(t => t.InstitutionTypeId == request.InstitutionTypeId, ct))
            throw new NotFoundException($"Institution type {request.InstitutionTypeId} not found.");
        var entity = new DomainInstitution
        {
            InstitutionName = request.InstitutionName, Address = request.Address,
            EstablishmentDate = request.EstablishmentDate, AreaId = request.AreaId, InstitutionTypeId = request.InstitutionTypeId
        };
        _db.Institutions.Add(entity);
        await _db.SaveChangesAsync(ct);
        var full = await _db.Institutions.Include(i => i.Area).ThenInclude(a => a.Governorate)
            .Include(i => i.InstitutionType).Include(i => i.InstitutionServices)
            .FirstAsync(i => i.InstitutionId == entity.InstitutionId, ct);
        return new InstitutionDto(full.InstitutionId, full.InstitutionName, full.Address, full.EstablishmentDate,
            full.AreaId, full.Area.AreaName, full.Area.GovernorateId, full.Area.Governorate.GovernorateName,
            full.InstitutionTypeId, full.InstitutionType.TypeName,
            InstitutionCompatibilityPolicy.GetSector(full.InstitutionType.TypeName).ToString(), 0);
    }

    public async Task<InstitutionDto> UpdateInstitutionAsync(int institutionId, UpdateInstitutionRequest request, CancellationToken ct = default)
    {
        var entity = await _db.Institutions.FindAsync(new object[] { institutionId }, ct)
                     ?? throw new NotFoundException($"Institution {institutionId} not found.");
        if (!await _db.Areas.AnyAsync(a => a.AreaId == request.AreaId, ct))
            throw new NotFoundException($"Area {request.AreaId} not found.");
        entity.InstitutionName = request.InstitutionName;
        entity.Address = request.Address;
        entity.EstablishmentDate = request.EstablishmentDate;
        entity.AreaId = request.AreaId;
        entity.InstitutionTypeId = request.InstitutionTypeId;
        await _db.SaveChangesAsync(ct);
        var full = await _db.Institutions.Include(i => i.Area).ThenInclude(a => a.Governorate)
            .Include(i => i.InstitutionType).Include(i => i.InstitutionServices)
            .FirstAsync(i => i.InstitutionId == institutionId, ct);
        return new InstitutionDto(full.InstitutionId, full.InstitutionName, full.Address, full.EstablishmentDate,
            full.AreaId, full.Area.AreaName, full.Area.GovernorateId, full.Area.Governorate.GovernorateName,
            full.InstitutionTypeId, full.InstitutionType.TypeName,
            InstitutionCompatibilityPolicy.GetSector(full.InstitutionType.TypeName).ToString(), full.InstitutionServices.Count);
    }

    public async Task DeleteInstitutionAsync(int institutionId, CancellationToken ct = default)
    {
        var entity = await _db.Institutions.Include(i => i.InstitutionServices)
            .FirstOrDefaultAsync(i => i.InstitutionId == institutionId, ct)
            ?? throw new NotFoundException($"Institution {institutionId} not found.");
        if (entity.InstitutionServices.Any()) throw new ConflictException("Cannot delete institution with active services.");
        _db.Institutions.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }
}

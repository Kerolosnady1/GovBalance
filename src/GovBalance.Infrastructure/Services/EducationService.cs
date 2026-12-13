using GovBalance.Application.Common;
using GovBalance.Application.DTOs.Education;
using GovBalance.Application.Interfaces;
using GovBalance.Application.Services;
using GovBalance.Domain.Constants;
using GovBalance.Domain.Entities;
using GovBalance.Domain.Exceptions;
using GovBalance.Domain.Policies;
using GovBalance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GovBalance.Infrastructure.Services;

public class EducationService : IEducationService
{
    private readonly GovBalanceDbContext _db;
    private readonly IGradingConfigurationService _grading;

    public EducationService(GovBalanceDbContext db, IGradingConfigurationService grading)
    { _db = db; _grading = grading; }

    public async Task<IReadOnlyList<AcademicYearDto>> GetAcademicYearsAsync(CancellationToken ct = default)
    {
        return await _db.AcademicYears
            .AsNoTracking()
            .OrderByDescending(y => y.StartDate)
            .Select(y => new AcademicYearDto(y.AcademicYearId, y.YearName, y.StartDate, y.EndDate, y.StudentResults.Count))
            .ToListAsync(ct);
    }

    public async Task<AcademicYearDto> CreateAcademicYearAsync(CreateAcademicYearRequest request, CancellationToken ct = default)
    {
        if (request.EndDate <= request.StartDate) throw new DomainValidationException("End date must be after start date.");
        if (await _db.AcademicYears.AnyAsync(y => y.YearName == request.YearName, ct))
            throw new ConflictException($"Academic year '{request.YearName}' already exists.");
        var entity = new AcademicYear { YearName = request.YearName, StartDate = request.StartDate, EndDate = request.EndDate };
        _db.AcademicYears.Add(entity);
        await _db.SaveChangesAsync(ct);
        return new AcademicYearDto(entity.AcademicYearId, entity.YearName, entity.StartDate, entity.EndDate, 0);
    }

    public async Task<AcademicYearDto> UpdateAcademicYearAsync(int academicYearId, UpdateAcademicYearRequest request, CancellationToken ct = default)
    {
        var entity = await _db.AcademicYears.Include(y => y.StudentResults).FirstOrDefaultAsync(y => y.AcademicYearId == academicYearId, ct)
                     ?? throw new NotFoundException($"Academic year {academicYearId} not found.");
        if (request.EndDate <= request.StartDate) throw new DomainValidationException("End date must be after start date.");
        entity.YearName = request.YearName;
        entity.StartDate = request.StartDate;
        entity.EndDate = request.EndDate;
        await _db.SaveChangesAsync(ct);
        return new AcademicYearDto(entity.AcademicYearId, entity.YearName, entity.StartDate, entity.EndDate, entity.StudentResults.Count);
    }

    public async Task<PagedResult<StudentDto>> GetStudentsAsync(EducationFilterQuery query, CancellationToken ct = default)
    {
        var q = _db.Students.AsNoTracking();
        if (query.InstitutionId.HasValue) q = q.Where(s => s.InstitutionId == query.InstitutionId.Value);
        if (query.GovernorateId.HasValue) q = q.Where(s => s.Institution.Area.GovernorateId == query.GovernorateId.Value);
        if (!string.IsNullOrWhiteSpace(query.Search))
            q = q.Where(s => s.StudentName.Contains(query.Search) || s.StudentCode.Contains(query.Search));
        var total = await q.CountAsync(ct);
        var dtos = await q.OrderBy(s => s.StudentName)
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(s => new StudentDto(
                s.StudentId,
                s.StudentCode,
                s.StudentName,
                s.InstitutionId,
                s.Institution.InstitutionName,
                s.Institution.Area.GovernorateId,
                s.Institution.Area.Governorate.GovernorateName,
                s.StudentResults.Count))
            .ToListAsync(ct);
        return new PagedResult<StudentDto> { Items = dtos, TotalCount = total, PageNumber = query.PageNumber, PageSize = query.PageSize };
    }

    public async Task<StudentDto> CreateStudentAsync(CreateStudentRequest request, CancellationToken ct = default)
    {
        var institution = await _db.Institutions.Include(i => i.InstitutionType)
            .FirstOrDefaultAsync(i => i.InstitutionId == request.InstitutionId, ct)
            ?? throw new NotFoundException($"Institution {request.InstitutionId} not found.");
        if (!InstitutionCompatibilityPolicy.IsEducationalInstitution(institution.InstitutionType.TypeName))
            throw new DomainValidationException("Students can only be registered to educational institutions.");
        if (await _db.Students.AnyAsync(s => s.InstitutionId == request.InstitutionId && s.StudentCode == request.StudentCode, ct))
            throw new ConflictException($"Student code '{request.StudentCode}' already exists in this institution.");
        var entity = new Student { StudentCode = request.StudentCode, StudentName = request.StudentName, InstitutionId = request.InstitutionId };
        _db.Students.Add(entity);
        await _db.SaveChangesAsync(ct);
        var full = await _db.Students.Include(s => s.Institution).ThenInclude(i => i.Area).ThenInclude(a => a.Governorate)
            .FirstAsync(s => s.StudentId == entity.StudentId, ct);
        return new StudentDto(full.StudentId, full.StudentCode, full.StudentName, full.InstitutionId,
            full.Institution.InstitutionName, full.Institution.Area.GovernorateId, full.Institution.Area.Governorate.GovernorateName, 0);
    }

    public async Task<StudentDto> UpdateStudentAsync(int studentId, UpdateStudentRequest request, CancellationToken ct = default)
    {
        var entity = await _db.Students.Include(s => s.Institution).ThenInclude(i => i.Area).ThenInclude(a => a.Governorate)
            .Include(s => s.StudentResults).FirstOrDefaultAsync(s => s.StudentId == studentId, ct)
            ?? throw new NotFoundException($"Student {studentId} not found.");
        if (request.StudentCode != entity.StudentCode)
        {
            if (await _db.Students.AnyAsync(s => s.InstitutionId == entity.InstitutionId && s.StudentCode == request.StudentCode && s.StudentId != studentId, ct))
                throw new ConflictException($"Student code '{request.StudentCode}' already exists in this institution.");
            entity.StudentCode = request.StudentCode;
        }
        entity.StudentName = request.StudentName;
        await _db.SaveChangesAsync(ct);
        return new StudentDto(entity.StudentId, entity.StudentCode, entity.StudentName, entity.InstitutionId,
            entity.Institution.InstitutionName, entity.Institution.Area.GovernorateId, entity.Institution.Area.Governorate.GovernorateName,
            entity.StudentResults.Count);
    }

    public async Task DeleteStudentAsync(int studentId, CancellationToken ct = default)
    {
        var entity = await _db.Students.Include(s => s.StudentResults).FirstOrDefaultAsync(s => s.StudentId == studentId, ct)
                     ?? throw new NotFoundException($"Student {studentId} not found.");
        if (entity.StudentResults.Any()) throw new ConflictException("Cannot delete student with existing results.");
        _db.Students.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<PagedResult<StudentResultDto>> GetStudentResultsAsync(EducationFilterQuery query, CancellationToken ct = default)
    {
        var config = await _grading.GetConfigurationAsync(ct);
        var q = _db.StudentResults.AsNoTracking();
        if (query.InstitutionId.HasValue) q = q.Where(r => r.Student.InstitutionId == query.InstitutionId.Value);
        if (query.GovernorateId.HasValue) q = q.Where(r => r.Student.Institution.Area.GovernorateId == query.GovernorateId.Value);
        if (query.AcademicYearId.HasValue) q = q.Where(r => r.AcademicYearId == query.AcademicYearId.Value);
        if (!string.IsNullOrWhiteSpace(query.ResultStatus)) q = q.Where(r => r.ResultStatus == query.ResultStatus);
        var total = await q.CountAsync(ct);
        var rows = await q.OrderByDescending(r => r.AcademicYear.StartDate).ThenBy(r => r.Student.StudentName)
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(r => new
            {
                r.StudentResultId,
                r.StudentId,
                r.Student.StudentCode,
                r.Student.StudentName,
                r.Student.InstitutionId,
                r.Student.Institution.InstitutionTypeId,
                r.Student.Institution.InstitutionName,
                r.Student.Institution.Area.GovernorateId,
                r.Student.Institution.Area.Governorate.GovernorateName,
                r.AcademicYearId,
                r.AcademicYear.YearName,
                r.TotalScore,
                r.ResultStatus
            })
            .ToListAsync(ct);
        var dtos = rows.Select(r =>
        {
            var rule = config.ResolveRule(r.AcademicYearId, r.InstitutionTypeId, r.InstitutionId);
            return new StudentResultDto(r.StudentResultId, r.StudentId, r.StudentCode, r.StudentName,
                r.InstitutionId, r.InstitutionName,
                r.GovernorateId, r.GovernorateName,
                r.AcademicYearId, r.YearName, r.TotalScore, rule.MaxScore, rule.PassingThreshold, r.ResultStatus);
        }).ToList();
        return new PagedResult<StudentResultDto> { Items = dtos, TotalCount = total, PageNumber = query.PageNumber, PageSize = query.PageSize };
    }

    public async Task<StudentResultDto> CreateStudentResultAsync(CreateStudentResultRequest request, CancellationToken ct = default)
    {
        var config = await _grading.GetConfigurationAsync(ct);
        var student = await _db.Students.Include(s => s.Institution).ThenInclude(i => i.InstitutionType)
            .FirstOrDefaultAsync(s => s.StudentId == request.StudentId, ct)
            ?? throw new NotFoundException($"Student {request.StudentId} not found.");
        if (!await _db.AcademicYears.AnyAsync(y => y.AcademicYearId == request.AcademicYearId, ct))
            throw new NotFoundException($"Academic year {request.AcademicYearId} not found.");
        if (await _db.StudentResults.AnyAsync(r => r.StudentId == request.StudentId && r.AcademicYearId == request.AcademicYearId, ct))
            throw new ConflictException("A result already exists for this student and academic year.");
        var rule = config.ResolveRule(request.AcademicYearId, student.Institution.InstitutionTypeId, student.InstitutionId);
        var status = AnalyticsCalculator.EvaluateStudentResultStatus(request.TotalScore, rule);
        var entity = new StudentResult { StudentId = request.StudentId, AcademicYearId = request.AcademicYearId, TotalScore = request.TotalScore, ResultStatus = status };
        _db.StudentResults.Add(entity);
        await _db.SaveChangesAsync(ct);
        var full = await _db.StudentResults
            .Include(r => r.Student).ThenInclude(s => s.Institution).ThenInclude(i => i.Area).ThenInclude(a => a.Governorate)
            .Include(r => r.Student).ThenInclude(s => s.Institution).ThenInclude(i => i.InstitutionType)
            .Include(r => r.AcademicYear).FirstAsync(r => r.StudentResultId == entity.StudentResultId, ct);
        var r2 = config.ResolveRule(full.AcademicYearId, full.Student.Institution.InstitutionTypeId, full.Student.InstitutionId);
        return new StudentResultDto(full.StudentResultId, full.StudentId, full.Student.StudentCode, full.Student.StudentName,
            full.Student.InstitutionId, full.Student.Institution.InstitutionName,
            full.Student.Institution.Area.GovernorateId, full.Student.Institution.Area.Governorate.GovernorateName,
            full.AcademicYearId, full.AcademicYear.YearName, full.TotalScore, r2.MaxScore, r2.PassingThreshold, full.ResultStatus);
    }

    public async Task<StudentResultDto> UpdateStudentResultAsync(int studentResultId, UpdateStudentResultRequest request, CancellationToken ct = default)
    {
        var config = await _grading.GetConfigurationAsync(ct);
        var entity = await _db.StudentResults
            .Include(r => r.Student).ThenInclude(s => s.Institution).ThenInclude(i => i.InstitutionType)
            .Include(r => r.AcademicYear)
            .FirstOrDefaultAsync(r => r.StudentResultId == studentResultId, ct)
            ?? throw new NotFoundException($"Student result {studentResultId} not found.");
        var rule = config.ResolveRule(entity.AcademicYearId, entity.Student.Institution.InstitutionTypeId, entity.Student.InstitutionId);
        entity.TotalScore = request.TotalScore;
        entity.ResultStatus = AnalyticsCalculator.EvaluateStudentResultStatus(request.TotalScore, rule);
        await _db.SaveChangesAsync(ct);
        var full = await _db.StudentResults
            .Include(r => r.Student).ThenInclude(s => s.Institution).ThenInclude(i => i.Area).ThenInclude(a => a.Governorate)
            .Include(r => r.Student).ThenInclude(s => s.Institution).ThenInclude(i => i.InstitutionType)
            .Include(r => r.AcademicYear).FirstAsync(r => r.StudentResultId == studentResultId, ct);
        return new StudentResultDto(full.StudentResultId, full.StudentId, full.Student.StudentCode, full.Student.StudentName,
            full.Student.InstitutionId, full.Student.Institution.InstitutionName,
            full.Student.Institution.Area.GovernorateId, full.Student.Institution.Area.Governorate.GovernorateName,
            full.AcademicYearId, full.AcademicYear.YearName, full.TotalScore, rule.MaxScore, rule.PassingThreshold, full.ResultStatus);
    }

    public async Task DeleteStudentResultAsync(int studentResultId, CancellationToken ct = default)
    {
        var entity = await _db.StudentResults.FindAsync(new object[] { studentResultId }, ct)
                     ?? throw new NotFoundException($"Student result {studentResultId} not found.");
        _db.StudentResults.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<EducationAnalyticsDto> GetAnalyticsAsync(EducationFilterQuery query, CancellationToken ct = default)
    {
        var config = await _grading.GetConfigurationAsync(ct);
        var q = _db.StudentResults
            .AsNoTracking()
            .Include(r => r.Student).ThenInclude(s => s.Institution).ThenInclude(i => i.Area).ThenInclude(a => a.Governorate)
            .Include(r => r.Student).ThenInclude(s => s.Institution).ThenInclude(i => i.InstitutionType)
            .Include(r => r.AcademicYear)
            .AsQueryable();
        if (query.GovernorateId.HasValue) q = q.Where(r => r.Student.Institution.Area.GovernorateId == query.GovernorateId.Value);
        if (query.InstitutionId.HasValue) q = q.Where(r => r.Student.InstitutionId == query.InstitutionId.Value);
        if (query.AcademicYearId.HasValue) q = q.Where(r => r.AcademicYearId == query.AcademicYearId.Value);

        var results = await q.ToListAsync(ct);
        var totalEval = results.Count;
        var passed = results.Count(r => r.ResultStatus == DomainStatuses.StudentResult.Pass);
        var failed = results.Count(r => r.ResultStatus == DomainStatuses.StudentResult.Fail);
        var avgScore = totalEval > 0 ? (decimal?)Math.Round(results.Average(r => (double)r.TotalScore), 2) : null;
        var totalStudents = await _db.Students.CountAsync(ct);

        // Top 10
        var top = results.OrderByDescending(r => r.TotalScore).Take(10)
            .Select((r, idx) =>
            {
                var rule = config.ResolveRule(r.AcademicYearId, r.Student.Institution.InstitutionTypeId, r.Student.InstitutionId);
                return new TopStudentDto(idx + 1, r.StudentId, r.Student.StudentCode, r.Student.StudentName,
                    r.Student.InstitutionId, r.Student.Institution.InstitutionName,
                    r.Student.Institution.Area.GovernorateId, r.Student.Institution.Area.Governorate.GovernorateName,
                    r.AcademicYearId, r.AcademicYear.YearName, r.TotalScore, rule.MaxScore,
                    rule.MaxScore > 0 ? Math.Round(r.TotalScore * 100 / rule.MaxScore, 2) : 0,
                    r.ResultStatus);
            }).ToList();

        // By school
        var bySchool = results.GroupBy(r => new { r.Student.InstitutionId, r.Student.Institution.InstitutionName, r.Student.Institution.Area.GovernorateId, GovName = r.Student.Institution.Area.Governorate.GovernorateName })
            .Select(g =>
            {
                var gPass = g.Count(r => r.ResultStatus == DomainStatuses.StudentResult.Pass);
                var gFail = g.Count(r => r.ResultStatus == DomainStatuses.StudentResult.Fail);
                var gAvg = g.Count() > 0 ? (decimal?)Math.Round(g.Average(r => (double)r.TotalScore), 2) : null;
                return new SchoolEducationSummaryDto(g.Key.InstitutionId, g.Key.InstitutionName, g.Key.GovernorateId, g.Key.GovName,
                    g.Count(), gPass, gFail, gAvg,
                    AnalyticsCalculator.SafePercentage(gPass, g.Count()),
                    AnalyticsCalculator.SafePercentage(gFail, g.Count()));
            }).OrderByDescending(x => x.TotalStudentsWithResults).ToList();

        // By governorate
        var byGov = results.GroupBy(r => new { r.Student.Institution.Area.GovernorateId, GovName = r.Student.Institution.Area.Governorate.GovernorateName })
            .Select(g =>
            {
                var gPass = g.Count(r => r.ResultStatus == DomainStatuses.StudentResult.Pass);
                var gFail = g.Count(r => r.ResultStatus == DomainStatuses.StudentResult.Fail);
                var gAvg = g.Count() > 0 ? (decimal?)Math.Round(g.Average(r => (double)r.TotalScore), 2) : null;
                var sCount = g.Select(r => r.Student.InstitutionId).Distinct().Count();
                return new GovernorateEducationSummaryDto(g.Key.GovernorateId, g.Key.GovName, sCount, g.Count(), gPass, gFail, gAvg,
                    AnalyticsCalculator.SafePercentage(gPass, g.Count()),
                    AnalyticsCalculator.SafePercentage(gFail, g.Count()));
            }).OrderByDescending(x => x.TotalStudentsWithResults).ToList();

        // By academic year
        var byYear = results.GroupBy(r => new { r.AcademicYearId, r.AcademicYear.YearName })
            .OrderBy(g => g.Key.YearName)
            .Select(g =>
            {
                var gPass = g.Count(r => r.ResultStatus == DomainStatuses.StudentResult.Pass);
                var gFail = g.Count(r => r.ResultStatus == DomainStatuses.StudentResult.Fail);
                var gAvg = g.Count() > 0 ? (decimal?)Math.Round(g.Average(r => (double)r.TotalScore), 2) : null;
                return new AcademicYearComparisonDto(g.Key.AcademicYearId, g.Key.YearName, g.Count(), gPass, gFail, gAvg,
                    AnalyticsCalculator.SafePercentage(gPass, g.Count()));
            }).ToList();

        return new EducationAnalyticsDto(totalStudents, totalEval, passed, failed,
            AnalyticsCalculator.SafePercentage(passed, totalEval),
            AnalyticsCalculator.SafePercentage(failed, totalEval),
            avgScore, config.DefaultMaxScore, config.DefaultPassingThreshold,
            top, bySchool, byGov, byYear);
    }
}

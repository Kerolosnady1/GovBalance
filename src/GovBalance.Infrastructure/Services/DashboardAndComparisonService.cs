using GovBalance.Application.DTOs.Dashboard;
using GovBalance.Application.Interfaces;
using GovBalance.Application.Services;
using GovBalance.Domain.Constants;
using GovBalance.Domain.Policies;
using GovBalance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GovBalance.Infrastructure.Services;

public class DashboardAndComparisonService : IDashboardAndComparisonService
{
    private readonly GovBalanceDbContext _db;
    public DashboardAndComparisonService(GovBalanceDbContext db) => _db = db;

    private static bool IsHospitalType(string typeName) =>
        typeName.Contains("Hospital", StringComparison.OrdinalIgnoreCase);

    private static bool IsSchoolType(string typeName) =>
        (typeName.Contains("School", StringComparison.OrdinalIgnoreCase)
         || typeName.Contains("University", StringComparison.OrdinalIgnoreCase))
        && !typeName.Contains("Hospital", StringComparison.OrdinalIgnoreCase);

    private static bool IsPoliceType(string typeName) =>
        typeName.Contains("Police", StringComparison.OrdinalIgnoreCase);

    private static bool IsAmbulanceType(string typeName) =>
        typeName.Contains("Ambulance", StringComparison.OrdinalIgnoreCase);

    public async Task<NationalDashboardDto> GetNationalDashboardAsync(
        DateOnly? startDate,
        DateOnly? endDate,
        int? populationYear,
        CancellationToken ct = default)
    {
        var govList = await _db.Governorates
            .AsNoTracking()
            .OrderBy(g => g.GovernorateName)
            .Select(g => new { g.GovernorateId, g.GovernorateName })
            .ToListAsync(ct);

        var totalGov = govList.Count;
        var totalAreas = await _db.Areas.AsNoTracking().CountAsync(ct);

        // Population (single lightweight query for both national & per-governorate latest census)
        var popQ = _db.GovernoratePopulations.AsNoTracking();
        if (populationYear.HasValue)
            popQ = popQ.Where(p => p.PopulationYear == populationYear.Value);

        var allPops = await popQ.ToListAsync(ct);
        var latestPopByGov = allPops
            .GroupBy(p => p.GovernorateId)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(p => p.PopulationYear).First());

        var totalPop = latestPopByGov.Values.Sum(p => (long)p.PopulationCount);
        var popRefYear = latestPopByGov.Values.Select(p => (int?)p.PopulationYear).FirstOrDefault();

        // Institutions & service assignment counts in one scalar projection
        var instRows = await _db.Institutions
            .AsNoTracking()
            .Select(i => new
            {
                i.InstitutionId,
                GovernorateId = i.Area.GovernorateId,
                TypeName = i.InstitutionType.TypeName,
                ServicesCount = i.InstitutionServices.Count
            })
            .ToListAsync(ct);

        var totalInst = instRows.Count;
        var hospitals = instRows.Count(i => IsHospitalType(i.TypeName));
        var schools = instRows.Count(i => IsSchoolType(i.TypeName));
        var police = instRows.Count(i => IsPoliceType(i.TypeName));
        var ambulance = instRows.Count(i => IsAmbulanceType(i.TypeName));
        var other = totalInst - hospitals - schools - police - ambulance;
        var totalSvcAssignments = instRows.Sum(i => i.ServicesCount);

        var instDistribution = instRows
            .GroupBy(i => i.TypeName)
            .Select(g => new InstitutionTypeBreakdownDto(g.Key, g.Count()))
            .OrderByDescending(x => x.Count)
            .ToList();

        // Service types & governorate coverage without loading entity graphs
        var svcTypes = await _db.ServiceTypes
            .AsNoTracking()
            .Select(s => new { s.ServiceTypeId, s.ServiceCategory })
            .ToListAsync(ct);

        var totalSvcTypes = svcTypes.Count;

        var svcGovLinks = await _db.InstitutionServices
            .AsNoTracking()
            .Select(isvc => new { isvc.ServiceTypeId, isvc.Institution.Area.GovernorateId })
            .ToListAsync(ct);

        var svcLinksByType = svcGovLinks.ToLookup(x => x.ServiceTypeId);
        var svcAvailDtos = svcTypes
            .Select(s =>
            {
                var links = svcLinksByType[s.ServiceTypeId].ToList();
                var coveredGovs = links.Select(l => l.GovernorateId).Distinct().Count();
                var pct = totalGov > 0 ? Math.Round(coveredGovs * 100m / totalGov, 2) : 0m;
                return new ServiceAvailabilityIndicatorDto(
                    s.ServiceCategory ?? "",
                    1,
                    links.Count,
                    coveredGovs,
                    totalGov,
                    pct);
            })
            .OrderByDescending(x => x.CoveragePercentage)
            .ToList();

        // Server-side SQL GROUP BY aggregations per Governorate (zero row-level entity loading)
        var surgQ = _db.Surgeries.AsNoTracking();
        if (startDate.HasValue) surgQ = surgQ.Where(s => s.SurgeryDate >= startDate.Value);
        if (endDate.HasValue) surgQ = surgQ.Where(s => s.SurgeryDate <= endDate.Value);

        var surgByGov = await surgQ
            .GroupBy(s => new { s.InstitutionService.Institution.Area.GovernorateId, Outcome = s.SurgeryOutcome.OutcomeName })
            .Select(g => new { g.Key.GovernorateId, g.Key.Outcome, Count = g.Count() })
            .ToListAsync(ct);

        var totalSurgeries = surgByGov.Sum(x => x.Count);
        var natSurgSuccess = surgByGov
            .Where(x => x.Outcome.Equals("Successful", StringComparison.OrdinalIgnoreCase))
            .Sum(x => x.Count);
        var natSurgFail = surgByGov
            .Where(x => x.Outcome.Equals("Unsuccessful", StringComparison.OrdinalIgnoreCase))
            .Sum(x => x.Count);
        var (surgSuccessRate, surgFailureRate, surgClassified) = AnalyticsCalculator.ComputeSurgicalRates(natSurgSuccess, natSurgFail);

        var eduByGov = await _db.StudentResults
            .AsNoTracking()
            .GroupBy(r => new { r.Student.Institution.Area.GovernorateId, r.ResultStatus })
            .Select(g => new { g.Key.GovernorateId, g.Key.ResultStatus, Count = g.Count() })
            .ToListAsync(ct);

        var totalResults = eduByGov.Sum(x => x.Count);
        var passedCount = eduByGov
            .Where(x => x.ResultStatus == DomainStatuses.StudentResult.Pass)
            .Sum(x => x.Count);

        var policeQ = _db.PoliceReports.AsNoTracking();
        if (startDate.HasValue) policeQ = policeQ.Where(r => r.ReportDate >= startDate.Value);
        if (endDate.HasValue) policeQ = policeQ.Where(r => r.ReportDate <= endDate.Value);

        var policeByGov = await policeQ
            .GroupBy(r => new { r.InstitutionService.Institution.Area.GovernorateId, r.ReportStatus })
            .Select(g => new { g.Key.GovernorateId, g.Key.ReportStatus, Count = g.Count() })
            .ToListAsync(ct);

        var totalPolice = policeByGov.Sum(x => x.Count);
        var resolvedPolice = policeByGov
            .Where(x => x.ReportStatus == DomainStatuses.PoliceReport.Resolved)
            .Sum(x => x.Count);

        var ambQ = _db.AmbulanceIncidents.AsNoTracking();
        if (startDate.HasValue) ambQ = ambQ.Where(i => i.IncidentDate >= startDate.Value);
        if (endDate.HasValue) ambQ = ambQ.Where(i => i.IncidentDate <= endDate.Value);

        var ambByGov = await ambQ
            .GroupBy(i => i.InstitutionService.Institution.Area.GovernorateId)
            .Select(g => new
            {
                GovernorateId = g.Key,
                TotalCount = g.Count(),
                ValidCompletedCount = g.Count(i =>
                    i.IncidentStatus == DomainStatuses.AmbulanceIncident.Completed
                    && i.ResponseTimeMinutes != null
                    && i.ResponseTimeMinutes >= 0),
                ValidResponseSum = g
                    .Where(i =>
                        i.IncidentStatus == DomainStatuses.AmbulanceIncident.Completed
                        && i.ResponseTimeMinutes != null
                        && i.ResponseTimeMinutes >= 0)
                    .Sum(i => i.ResponseTimeMinutes) ?? 0m
            })
            .ToListAsync(ct);

        var totalAmb = ambByGov.Sum(x => x.TotalCount);
        var natValidAmbCount = ambByGov.Sum(x => x.ValidCompletedCount);
        var natValidAmbSum = ambByGov.Sum(x => x.ValidResponseSum);
        decimal? avgResp = natValidAmbCount > 0
            ? Math.Round(natValidAmbSum / natValidAmbCount, 2, MidpointRounding.AwayFromZero)
            : null;

        // Index lookups in memory over tiny aggregated dictionaries (O(G))
        var instLookup = instRows.ToLookup(x => x.GovernorateId);
        var surgLookup = surgByGov.ToLookup(x => x.GovernorateId);
        var eduLookup = eduByGov.ToLookup(x => x.GovernorateId);
        var polLookup = policeByGov.ToLookup(x => x.GovernorateId);
        var ambDict = ambByGov.ToDictionary(x => x.GovernorateId);

        var govSummaryDtos = govList.Select(g =>
        {
            latestPopByGov.TryGetValue(g.GovernorateId, out var latestPop);
            var gInst = instLookup[g.GovernorateId].ToList();
            var hCount = gInst.Count(i => IsHospitalType(i.TypeName));
            var schCount = gInst.Count(i => IsSchoolType(i.TypeName));
            var polCount = gInst.Count(i => IsPoliceType(i.TypeName));
            var ambCount = gInst.Count(i => IsAmbulanceType(i.TypeName));
            var svcCount = gInst.Sum(i => i.ServicesCount);

            var gSurg = surgLookup[g.GovernorateId].ToList();
            var gs = gSurg.Where(x => x.Outcome.Equals("Successful", StringComparison.OrdinalIgnoreCase)).Sum(x => x.Count);
            var gu = gSurg.Where(x => x.Outcome.Equals("Unsuccessful", StringComparison.OrdinalIgnoreCase)).Sum(x => x.Count);
            var (gsr, _, _) = AnalyticsCalculator.ComputeSurgicalRates(gs, gu);

            var gEdu = eduLookup[g.GovernorateId].ToList();
            var gEduTotal = gEdu.Sum(x => x.Count);
            var gEduPass = gEdu.Where(x => x.ResultStatus == DomainStatuses.StudentResult.Pass).Sum(x => x.Count);

            var gPol = polLookup[g.GovernorateId].ToList();
            var gPolTotal = gPol.Sum(x => x.Count);
            var gPolResolved = gPol.Where(x => x.ReportStatus == DomainStatuses.PoliceReport.Resolved).Sum(x => x.Count);

            decimal? govAvgResp = null;
            if (ambDict.TryGetValue(g.GovernorateId, out var gAmb) && gAmb.ValidCompletedCount > 0)
            {
                govAvgResp = Math.Round(gAmb.ValidResponseSum / gAmb.ValidCompletedCount, 2, MidpointRounding.AwayFromZero);
            }

            return new GovernorateOverviewRowDto(
                g.GovernorateId,
                g.GovernorateName,
                latestPop?.PopulationYear,
                latestPop?.PopulationCount,
                gInst.Count,
                hCount,
                schCount,
                polCount,
                ambCount,
                svcCount,
                AnalyticsCalculator.Per100k(gInst.Count, latestPop?.PopulationCount),
                AnalyticsCalculator.Per100k(hCount, latestPop?.PopulationCount),
                AnalyticsCalculator.Per100k(schCount, latestPop?.PopulationCount),
                gsr,
                AnalyticsCalculator.SafePercentage(gEduPass, gEduTotal),
                AnalyticsCalculator.SafePercentage(gPolResolved, gPolTotal),
                govAvgResp);
        }).ToList();

        return new NationalDashboardDto(
            totalGov,
            totalAreas,
            totalInst,
            hospitals,
            schools,
            police,
            ambulance,
            other,
            totalSvcTypes,
            totalSvcAssignments,
            totalPop,
            popRefYear,
            AnalyticsCalculator.Per100k(totalInst, totalPop > 0 ? (int?)Math.Min(totalPop, int.MaxValue) : null),
            totalSurgeries,
            surgClassified,
            surgSuccessRate,
            surgFailureRate,
            totalResults,
            AnalyticsCalculator.SafePercentage(passedCount, totalResults),
            AnalyticsCalculator.SafePercentage(totalResults - passedCount, totalResults),
            totalPolice,
            AnalyticsCalculator.SafePercentage(resolvedPolice, totalPolice),
            totalAmb,
            avgResp,
            instDistribution,
            svcAvailDtos,
            govSummaryDtos,
            new List<NationalTrendPointDto>());
    }

    public async Task<GovernorateComparisonReportDto> CompareGovernoratesAsync(
        GovernorateComparisonQuery query,
        CancellationToken ct = default)
    {
        if (!query.GovernorateIds.Any())
            throw new Domain.Exceptions.DomainValidationException("At least one governorate ID is required.");

        var govIds = query.GovernorateIds;

        var govs = await _db.Governorates
            .AsNoTracking()
            .Where(g => govIds.Contains(g.GovernorateId))
            .OrderBy(g => g.GovernorateName)
            .Select(g => new { g.GovernorateId, g.GovernorateName })
            .ToListAsync(ct);

        var pops = await _db.GovernoratePopulations
            .AsNoTracking()
            .Where(p => govIds.Contains(p.GovernorateId)
                        && (!query.PopulationYear.HasValue || p.PopulationYear == query.PopulationYear.Value))
            .ToListAsync(ct);

        var popByGov = pops
            .GroupBy(p => p.GovernorateId)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(p => p.PopulationYear).First());

        var instRows = await _db.Institutions
            .AsNoTracking()
            .Where(i => govIds.Contains(i.Area.GovernorateId))
            .Select(i => new { i.Area.GovernorateId, TypeName = i.InstitutionType.TypeName })
            .ToListAsync(ct);

        var svcRows = await _db.InstitutionServices
            .AsNoTracking()
            .Where(s => govIds.Contains(s.Institution.Area.GovernorateId))
            .Select(s => new { s.Institution.Area.GovernorateId, s.ServiceType.ServiceCategory })
            .ToListAsync(ct);

        var surgQ = _db.Surgeries.AsNoTracking().Where(s => govIds.Contains(s.InstitutionService.Institution.Area.GovernorateId));
        if (query.StartDate.HasValue) surgQ = surgQ.Where(s => s.SurgeryDate >= query.StartDate.Value);
        if (query.EndDate.HasValue) surgQ = surgQ.Where(s => s.SurgeryDate <= query.EndDate.Value);
        var surgByGov = await surgQ
            .GroupBy(s => new { s.InstitutionService.Institution.Area.GovernorateId, Outcome = s.SurgeryOutcome.OutcomeName })
            .Select(g => new { g.Key.GovernorateId, g.Key.Outcome, Count = g.Count() })
            .ToListAsync(ct);

        var resQ = _db.StudentResults.AsNoTracking().Where(r => govIds.Contains(r.Student.Institution.Area.GovernorateId));
        if (query.AcademicYearId.HasValue) resQ = resQ.Where(r => r.AcademicYearId == query.AcademicYearId.Value);
        var eduByGov = await resQ
            .GroupBy(r => r.Student.Institution.Area.GovernorateId)
            .Select(g => new
            {
                GovernorateId = g.Key,
                TotalResults = g.Count(),
                PassedResults = g.Count(r => r.ResultStatus == DomainStatuses.StudentResult.Pass),
                DistinctStudents = g.Select(r => r.StudentId).Distinct().Count()
            })
            .ToListAsync(ct);

        // When no AcademicYearId filter is applied, include students even if they have 0 results to match original behavior
        Dictionary<int, int>? allStudentsByGov = null;
        if (!query.AcademicYearId.HasValue)
        {
            allStudentsByGov = await _db.Students
                .AsNoTracking()
                .Where(s => govIds.Contains(s.Institution.Area.GovernorateId))
                .GroupBy(s => s.Institution.Area.GovernorateId)
                .Select(g => new { GovernorateId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.GovernorateId, x => x.Count, ct);
        }

        var polQ = _db.PoliceReports.AsNoTracking().Where(r => govIds.Contains(r.InstitutionService.Institution.Area.GovernorateId));
        if (query.StartDate.HasValue) polQ = polQ.Where(r => r.ReportDate >= query.StartDate.Value);
        if (query.EndDate.HasValue) polQ = polQ.Where(r => r.ReportDate <= query.EndDate.Value);
        var polByGov = await polQ
            .GroupBy(r => new { r.InstitutionService.Institution.Area.GovernorateId, r.ReportStatus })
            .Select(g => new { g.Key.GovernorateId, g.Key.ReportStatus, Count = g.Count() })
            .ToListAsync(ct);

        var ambQ = _db.AmbulanceIncidents.AsNoTracking().Where(a => govIds.Contains(a.InstitutionService.Institution.Area.GovernorateId));
        if (query.StartDate.HasValue) ambQ = ambQ.Where(a => a.IncidentDate >= query.StartDate.Value);
        if (query.EndDate.HasValue) ambQ = ambQ.Where(a => a.IncidentDate <= query.EndDate.Value);
        var ambByGov = await ambQ
            .GroupBy(a => a.InstitutionService.Institution.Area.GovernorateId)
            .Select(g => new
            {
                GovernorateId = g.Key,
                TotalCount = g.Count(),
                CompletedCount = g.Count(a => a.IncidentStatus == DomainStatuses.AmbulanceIncident.Completed),
                ValidCompletedCount = g.Count(a =>
                    a.IncidentStatus == DomainStatuses.AmbulanceIncident.Completed
                    && a.ResponseTimeMinutes != null
                    && a.ResponseTimeMinutes >= 0),
                ValidResponseSum = g
                    .Where(a =>
                        a.IncidentStatus == DomainStatuses.AmbulanceIncident.Completed
                        && a.ResponseTimeMinutes != null
                        && a.ResponseTimeMinutes >= 0)
                    .Sum(a => a.ResponseTimeMinutes) ?? 0m
            })
            .ToListAsync(ct);

        var instLookup = instRows.ToLookup(x => x.GovernorateId);
        var svcLookup = svcRows.ToLookup(x => x.GovernorateId);
        var surgLookup = surgByGov.ToLookup(x => x.GovernorateId);
        var eduDict = eduByGov.ToDictionary(x => x.GovernorateId);
        var polLookup = polByGov.ToLookup(x => x.GovernorateId);
        var ambDict = ambByGov.ToDictionary(x => x.GovernorateId);

        var items = govs.Select(g =>
        {
            popByGov.TryGetValue(g.GovernorateId, out var latestPop);
            var gInst = instLookup[g.GovernorateId].ToList();
            var gSvc = svcLookup[g.GovernorateId].ToList();

            var hCount = gInst.Count(i => IsHospitalType(i.TypeName));
            var schCount = gInst.Count(i => IsSchoolType(i.TypeName));
            var polCount = gInst.Count(i => IsPoliceType(i.TypeName));
            var ambCount = gInst.Count(i => IsAmbulanceType(i.TypeName));

            var gSurg = surgLookup[g.GovernorateId].ToList();
            var surgTotal = gSurg.Sum(x => x.Count);
            var gs = gSurg.Where(x => x.Outcome.Equals("Successful", StringComparison.OrdinalIgnoreCase)).Sum(x => x.Count);
            var gu = gSurg.Where(x => x.Outcome.Equals("Unsuccessful", StringComparison.OrdinalIgnoreCase)).Sum(x => x.Count);
            var (gsr, _, gc) = AnalyticsCalculator.ComputeSurgicalRates(gs, gu);

            eduDict.TryGetValue(g.GovernorateId, out var gEdu);
            var resultsTotal = gEdu?.TotalResults ?? 0;
            var passed = gEdu?.PassedResults ?? 0;
            var studentCount = allStudentsByGov != null
                ? (allStudentsByGov.TryGetValue(g.GovernorateId, out var sc) ? sc : 0)
                : (gEdu?.DistinctStudents ?? 0);

            var gPol = polLookup[g.GovernorateId].ToList();
            var polTotal = gPol.Sum(x => x.Count);
            var resolved = gPol.Where(x => x.ReportStatus == DomainStatuses.PoliceReport.Resolved).Sum(x => x.Count);

            ambDict.TryGetValue(g.GovernorateId, out var gAmb);
            var ambTotal = gAmb?.TotalCount ?? 0;
            var ambCompleted = gAmb?.CompletedCount ?? 0;
            decimal? avgR = gAmb is { ValidCompletedCount: > 0 }
                ? Math.Round(gAmb.ValidResponseSum / gAmb.ValidCompletedCount, 2, MidpointRounding.AwayFromZero)
                : null;

            var hcSvc = gSvc.Count(s => s.ServiceCategory?.Equals("Healthcare", StringComparison.OrdinalIgnoreCase) == true);
            var eduSvc = gSvc.Count(s => s.ServiceCategory?.Equals("Education", StringComparison.OrdinalIgnoreCase) == true);
            var secSvc = gSvc.Count(s => s.ServiceCategory?.Equals("Security", StringComparison.OrdinalIgnoreCase) == true);
            var ambSvc = gSvc.Count(s => s.ServiceCategory?.Equals("Ambulance", StringComparison.OrdinalIgnoreCase) == true);

            var completeness = ((latestPop != null ? 1 : 0)
                                + (surgTotal > 0 ? 1 : 0)
                                + (resultsTotal > 0 ? 1 : 0)
                                + (polTotal > 0 ? 1 : 0)
                                + (ambTotal > 0 ? 1 : 0)) * 20m;

            return new GovernorateComparisonItemDto(
                g.GovernorateId,
                g.GovernorateName,
                latestPop?.PopulationYear,
                latestPop?.PopulationCount,
                latestPop != null,
                hCount,
                schCount,
                polCount,
                ambCount,
                gInst.Count,
                hcSvc,
                eduSvc,
                secSvc,
                ambSvc,
                AnalyticsCalculator.Per100k(hCount, latestPop?.PopulationCount),
                AnalyticsCalculator.Per100k(schCount, latestPop?.PopulationCount),
                AnalyticsCalculator.Per100k(polCount, latestPop?.PopulationCount),
                AnalyticsCalculator.Per100k(ambCount, latestPop?.PopulationCount),
                surgTotal,
                gc,
                AnalyticsCalculator.SafeRatio(surgTotal, hCount),
                gsr,
                schCount,
                studentCount,
                AnalyticsCalculator.SafeRatio(studentCount, schCount),
                AnalyticsCalculator.SafePercentage(passed, resultsTotal),
                polTotal,
                AnalyticsCalculator.Per100k(polTotal, latestPop?.PopulationCount),
                AnalyticsCalculator.SafePercentage(resolved, polTotal),
                ambTotal,
                AnalyticsCalculator.Per100k(ambTotal, latestPop?.PopulationCount),
                avgR,
                AnalyticsCalculator.SafePercentage(ambCompleted, ambTotal),
                completeness);
        }).ToList();

        var gaps = new List<EqualityGapAlertDto>();
        if (items.Count >= 2)
        {
            var avgInst = (decimal)items.Average(x => x.TotalInstitutions);
            if (avgInst > 0)
            {
                foreach (var item in items.Where(x => (decimal)x.TotalInstitutions < avgInst * 0.75m))
                {
                    gaps.Add(new EqualityGapAlertDto(
                        item.GovernorateId,
                        item.GovernorateName,
                        "Infrastructure",
                        "Total Institutions",
                        item.TotalInstitutions,
                        avgInst,
                        Math.Round((avgInst - item.TotalInstitutions) / avgInst * 100m, 2),
                        "High"));
                }
            }
        }

        var metricDefs = new List<MetricDefinitionNoteDto>
        {
            new("hospitalsPer100k", "Hospitals per 100k Population", "count(hospitals) / population × 100,000", "Per capita", "Excludes institutions without population data"),
            new("surgicalSuccessRate", "Surgical Success Rate", "Successful / (Successful + Unsuccessful) × 100", "Classified surgeries only (excludes unknown outcomes)", "Unknown/other outcomes excluded from denominator"),
            new("educationPassRate", "Education Pass Rate", "Passed / Total evaluated × 100", "All evaluated students", "Requires student results data"),
            new("policeResolutionRate", "Police Resolution Rate", "Resolved / Total reports × 100", "All report statuses", "Unresolved ≠ failed; cases may be under investigation"),
            new("avgAmbulanceResponse", "Avg. Ambulance Response (min)", "Mean of ResponseTime_Minutes", "Completed incidents with valid response time only", "Cancelled and Unable to Respond excluded from average")
        };

        var label = query.StartDate.HasValue && query.EndDate.HasValue
            ? $"{query.StartDate:yyyy-MM-dd} to {query.EndDate:yyyy-MM-dd}"
            : "All time";

        return new GovernorateComparisonReportDto(label, query.PopulationYear, "Per-capita and rate comparison", metricDefs, items, gaps);
    }

    public async Task<IReadOnlyList<InstitutionComparisonItemDto>> CompareInstitutionsAsync(
        InstitutionComparisonQuery query,
        CancellationToken ct = default)
    {
        var instQ = _db.Institutions
            .AsNoTracking()
            .Where(i => query.InstitutionIds.Contains(i.InstitutionId)
                        || (query.InstitutionIds.Count == 0 && i.InstitutionTypeId == query.InstitutionTypeId));

        if (query.GovernorateId.HasValue)
            instQ = instQ.Where(i => i.Area.GovernorateId == query.GovernorateId.Value);

        var institutions = await instQ
            .Select(i => new
            {
                i.InstitutionId,
                i.InstitutionName,
                TypeName = i.InstitutionType.TypeName,
                GovernorateName = i.Area.Governorate.GovernorateName,
                AreaName = i.Area.AreaName,
                ServicesCount = i.InstitutionServices.Count
            })
            .ToListAsync(ct);

        if (institutions.Count == 0)
            return [];

        var instIds = institutions.Select(i => i.InstitutionId).ToList();

        var surgQ = _db.Surgeries.AsNoTracking().Where(s => instIds.Contains(s.InstitutionService.InstitutionId));
        if (query.StartDate.HasValue) surgQ = surgQ.Where(s => s.SurgeryDate >= query.StartDate.Value);
        if (query.EndDate.HasValue) surgQ = surgQ.Where(s => s.SurgeryDate <= query.EndDate.Value);
        var surgLookup = (await surgQ
            .GroupBy(s => new { s.InstitutionService.InstitutionId, Outcome = s.SurgeryOutcome.OutcomeName })
            .Select(g => new { g.Key.InstitutionId, g.Key.Outcome, Count = g.Count() })
            .ToListAsync(ct)).ToLookup(x => x.InstitutionId);

        var eduQ = _db.StudentResults.AsNoTracking().Where(r => instIds.Contains(r.Student.InstitutionId));
        if (query.AcademicYearId.HasValue) eduQ = eduQ.Where(r => r.AcademicYearId == query.AcademicYearId.Value);
        var eduLookup = (await eduQ
            .GroupBy(r => new { r.Student.InstitutionId, r.ResultStatus })
            .Select(g => new { g.Key.InstitutionId, g.Key.ResultStatus, Count = g.Count() })
            .ToListAsync(ct)).ToLookup(x => x.InstitutionId);

        var polQ = _db.PoliceReports.AsNoTracking().Where(r => instIds.Contains(r.InstitutionService.InstitutionId));
        if (query.StartDate.HasValue) polQ = polQ.Where(r => r.ReportDate >= query.StartDate.Value);
        if (query.EndDate.HasValue) polQ = polQ.Where(r => r.ReportDate <= query.EndDate.Value);
        var polLookup = (await polQ
            .GroupBy(r => new { r.InstitutionService.InstitutionId, r.ReportStatus })
            .Select(g => new { g.Key.InstitutionId, g.Key.ReportStatus, Count = g.Count() })
            .ToListAsync(ct)).ToLookup(x => x.InstitutionId);

        var ambQ = _db.AmbulanceIncidents.AsNoTracking().Where(a => instIds.Contains(a.InstitutionService.InstitutionId));
        if (query.StartDate.HasValue) ambQ = ambQ.Where(a => a.IncidentDate >= query.StartDate.Value);
        if (query.EndDate.HasValue) ambQ = ambQ.Where(a => a.IncidentDate <= query.EndDate.Value);
        var ambDict = await ambQ
            .GroupBy(a => a.InstitutionService.InstitutionId)
            .Select(g => new
            {
                InstitutionId = g.Key,
                TotalCount = g.Count(),
                ValidCompletedCount = g.Count(a =>
                    a.IncidentStatus == DomainStatuses.AmbulanceIncident.Completed
                    && a.ResponseTimeMinutes != null
                    && a.ResponseTimeMinutes >= 0),
                ValidResponseSum = g
                    .Where(a =>
                        a.IncidentStatus == DomainStatuses.AmbulanceIncident.Completed
                        && a.ResponseTimeMinutes != null
                        && a.ResponseTimeMinutes >= 0)
                    .Sum(a => a.ResponseTimeMinutes) ?? 0m
            })
            .ToDictionaryAsync(x => x.InstitutionId, ct);

        return institutions.Select(inst =>
        {
            var sector = InstitutionCompatibilityPolicy.GetSector(inst.TypeName);
            int primaryCount = 0;
            decimal? primaryRate = null;
            string primaryLabel = "";
            string primaryUnit = "";

            if (sector == InstitutionSector.Healthcare)
            {
                var rows = surgLookup[inst.InstitutionId].ToList();
                primaryCount = rows.Sum(x => x.Count);
                var gs = rows.Where(x => x.Outcome.Equals("Successful", StringComparison.OrdinalIgnoreCase)).Sum(x => x.Count);
                var gu = rows.Where(x => x.Outcome.Equals("Unsuccessful", StringComparison.OrdinalIgnoreCase)).Sum(x => x.Count);
                (primaryRate, _, _) = AnalyticsCalculator.ComputeSurgicalRates(gs, gu);
                primaryLabel = "Surgical Success Rate";
                primaryUnit = "%";
            }
            else if (sector == InstitutionSector.Education)
            {
                var rows = eduLookup[inst.InstitutionId].ToList();
                primaryCount = rows.Sum(x => x.Count);
                var passed = rows.Where(x => x.ResultStatus == DomainStatuses.StudentResult.Pass).Sum(x => x.Count);
                primaryRate = AnalyticsCalculator.SafePercentage(passed, primaryCount);
                primaryLabel = "Pass Rate";
                primaryUnit = "%";
            }
            else if (sector == InstitutionSector.Police)
            {
                var rows = polLookup[inst.InstitutionId].ToList();
                primaryCount = rows.Sum(x => x.Count);
                var resolved = rows.Where(x => x.ReportStatus == DomainStatuses.PoliceReport.Resolved).Sum(x => x.Count);
                primaryRate = AnalyticsCalculator.SafePercentage(resolved, primaryCount);
                primaryLabel = "Resolution Rate";
                primaryUnit = "%";
            }
            else if (sector == InstitutionSector.Ambulance)
            {
                if (ambDict.TryGetValue(inst.InstitutionId, out var amb))
                {
                    primaryCount = amb.TotalCount;
                    primaryRate = amb.ValidCompletedCount > 0
                        ? Math.Round(amb.ValidResponseSum / amb.ValidCompletedCount, 2, MidpointRounding.AwayFromZero)
                        : null;
                }
                primaryLabel = "Avg Response Time";
                primaryUnit = "min";
            }

            return new InstitutionComparisonItemDto(
                inst.InstitutionId,
                inst.InstitutionName,
                inst.TypeName,
                sector.ToString(),
                inst.GovernorateName,
                inst.AreaName,
                inst.ServicesCount,
                primaryCount,
                primaryRate,
                primaryLabel,
                primaryUnit);
        }).OrderBy(x => x.GovernorateName).ThenBy(x => x.InstitutionName).ToList();
    }

    public async Task<IReadOnlyList<PeriodComparisonItemDto>> ComparePeriodsAsync(
        int? governorateId,
        CancellationToken ct = default)
    {
        var periods = await _db.ReportingPeriods
            .AsNoTracking()
            .OrderBy(p => p.StartDate)
            .Select(p => new { p.PeriodId, p.PeriodName, p.StartDate, p.EndDate })
            .ToListAsync(ct);

        var recQ = _db.StatisticalRecords.AsNoTracking();
        if (governorateId.HasValue)
            recQ = recQ.Where(r => r.InstitutionService.Institution.Area.GovernorateId == governorateId.Value);

        var statsByPeriod = await recQ
            .GroupBy(r => r.PeriodId)
            .Select(g => new
            {
                PeriodId = g.Key,
                Count = g.Count(),
                AvgValue = g.Average(r => (double?)r.MetricValue)
            })
            .ToDictionaryAsync(x => x.PeriodId, ct);

        return periods.Select(p =>
        {
            statsByPeriod.TryGetValue(p.PeriodId, out var st);
            var cnt = st?.Count ?? 0;
            var avgVal = st?.AvgValue != null ? (decimal?)Math.Round(st.AvgValue.Value, 2) : null;
            return new PeriodComparisonItemDto(p.PeriodId, p.PeriodName, p.StartDate, p.EndDate, cnt, avgVal, 0, null, 0, null, 0, null);
        }).ToList();
    }
}

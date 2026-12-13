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

    public async Task<NationalDashboardDto> GetNationalDashboardAsync(DateOnly? startDate, DateOnly? endDate, int? populationYear, CancellationToken ct = default)
    {
        var totalGov = await _db.Governorates.CountAsync(ct);
        var totalAreas = await _db.Areas.CountAsync(ct);
        var totalInst = await _db.Institutions.CountAsync(ct);
        var totalSvcTypes = await _db.ServiceTypes.CountAsync(ct);
        var totalSvcAssignments = await _db.InstitutionServices.CountAsync(ct);

        var instTypes = await _db.Institutions.Include(i => i.InstitutionType).Select(i => i.InstitutionType.TypeName).ToListAsync(ct);
        var hospitals = instTypes.Count(t => t.Contains("Hospital", StringComparison.OrdinalIgnoreCase));
        var schools = instTypes.Count(t => (t.Contains("School", StringComparison.OrdinalIgnoreCase)
                                          || t.Contains("University", StringComparison.OrdinalIgnoreCase))
                                          && !t.Contains("Hospital", StringComparison.OrdinalIgnoreCase));
        var police = instTypes.Count(t => t.Contains("Police", StringComparison.OrdinalIgnoreCase));
        var ambulance = instTypes.Count(t => t.Contains("Ambulance", StringComparison.OrdinalIgnoreCase));
        var other = totalInst - hospitals - schools - police - ambulance;

        // Population
        var popQ = _db.GovernoratePopulations.AsQueryable();
        if (populationYear.HasValue) popQ = popQ.Where(p => p.PopulationYear == populationYear.Value);
        var pops = await popQ.GroupBy(p => p.GovernorateId).Select(g => g.OrderByDescending(p => p.PopulationYear).First()).ToListAsync(ct);
        var totalPop = pops.Sum(p => (long)p.PopulationCount);
        var popRefYear = pops.Select(p => (int?)p.PopulationYear).FirstOrDefault();

        // Surgery stats
        var surgQ = _db.Surgeries.Include(s => s.SurgeryOutcome).AsQueryable();
        if (startDate.HasValue) surgQ = surgQ.Where(s => s.SurgeryDate >= startDate.Value);
        if (endDate.HasValue) surgQ = surgQ.Where(s => s.SurgeryDate <= endDate.Value);
        var surgeries = await surgQ.Select(s => s.SurgeryOutcome.OutcomeName).ToListAsync(ct);
        var successful = surgeries.Count(o => o.Equals("Successful", StringComparison.OrdinalIgnoreCase));
        var unsuccessful = surgeries.Count(o => o.Equals("Unsuccessful", StringComparison.OrdinalIgnoreCase));
        var (surgSuccessRate, surgFailureRate, surgClassified) = AnalyticsCalculator.ComputeSurgicalRates(successful, unsuccessful);

        // Education stats
        var resultsQ = _db.StudentResults.AsQueryable();
        var totalResults = await resultsQ.CountAsync(ct);
        var passedCount = await resultsQ.CountAsync(r => r.ResultStatus == DomainStatuses.StudentResult.Pass, ct);

        // Police stats
        var policeQ = _db.PoliceReports.AsQueryable();
        if (startDate.HasValue) policeQ = policeQ.Where(r => r.ReportDate >= startDate.Value);
        if (endDate.HasValue) policeQ = policeQ.Where(r => r.ReportDate <= endDate.Value);
        var totalPolice = await policeQ.CountAsync(ct);

        // Ambulance stats
        var ambQ = _db.AmbulanceIncidents.AsQueryable();
        if (startDate.HasValue) ambQ = ambQ.Where(i => i.IncidentDate >= startDate.Value);
        if (endDate.HasValue) ambQ = ambQ.Where(i => i.IncidentDate <= endDate.Value);
        var ambData = await ambQ.Select(i => new { i.IncidentStatus, i.ResponseTimeMinutes }).ToListAsync(ct);
        var (avgResp, _, _, _) = AnalyticsCalculator.ComputeAmbulanceResponseStats(ambData.Select(a => (a.IncidentStatus, a.ResponseTimeMinutes)));

        // Institution distribution by type
        var typeGroups = await _db.Institutions.Include(i => i.InstitutionType)
            .GroupBy(i => i.InstitutionType.TypeName)
            .Select(g => new { TypeName = g.Key, Count = g.Count() }).ToListAsync(ct);
        var instDistribution = typeGroups
            .Select(g => new InstitutionTypeBreakdownDto(g.TypeName, g.Count))
            .OrderByDescending(x => x.Count).ToList();

        // Service availability
        var svcAvail = await _db.ServiceTypes
            .Include(s => s.InstitutionServices).ThenInclude(isvc => isvc.Institution).ThenInclude(i => i.Area)
            .ToListAsync(ct);
        var govCount = totalGov;
        var svcAvailDtos = svcAvail.Select(s => new ServiceAvailabilityIndicatorDto(
            s.ServiceCategory ?? "",
            1,
            s.InstitutionServices.Count,
            s.InstitutionServices.Select(isvc => isvc.Institution.Area.GovernorateId).Distinct().Count(),
            govCount,
            govCount > 0 ? Math.Round(s.InstitutionServices.Select(isvc => isvc.Institution.Area.GovernorateId).Distinct().Count() * 100m / govCount, 2) : 0))
            .OrderByDescending(x => x.CoveragePercentage).ToList();

        // Governorate summaries
        var govSummaries = await _db.Governorates
            .Include(g => g.Areas).ThenInclude(a => a.Institutions).ThenInclude(i => i.InstitutionType)
            .Include(g => g.Areas).ThenInclude(a => a.Institutions).ThenInclude(i => i.InstitutionServices).ThenInclude(s => s.Surgeries).ThenInclude(s => s.SurgeryOutcome)
            .Include(g => g.Areas).ThenInclude(a => a.Institutions).ThenInclude(i => i.InstitutionServices).ThenInclude(s => s.AmbulanceIncidents)
            .Include(g => g.Areas).ThenInclude(a => a.Institutions).ThenInclude(i => i.InstitutionServices).ThenInclude(s => s.PoliceReports)
            .Include(g => g.Areas).ThenInclude(a => a.Institutions).ThenInclude(i => i.Students).ThenInclude(s => s.StudentResults)
            .Include(g => g.Populations)
            .ToListAsync(ct);

        var govSummaryDtos = govSummaries.Select(g =>
        {
            var latestPop = g.Populations.OrderByDescending(p => p.PopulationYear).FirstOrDefault();
            var allInst = g.Areas.SelectMany(a => a.Institutions).ToList();
            var allSvc = allInst.SelectMany(i => i.InstitutionServices).ToList();
            var govSurgeries = allSvc.SelectMany(s => s.Surgeries).ToList();
            var gs = govSurgeries.Count(s => s.SurgeryOutcome.OutcomeName.Equals("Successful", StringComparison.OrdinalIgnoreCase));
            var gu = govSurgeries.Count(s => s.SurgeryOutcome.OutcomeName.Equals("Unsuccessful", StringComparison.OrdinalIgnoreCase));
            var (gsr, _, _) = AnalyticsCalculator.ComputeSurgicalRates(gs, gu);
            var govResults = allInst.SelectMany(i => i.Students).SelectMany(s => s.StudentResults).ToList();
            var govPassed = govResults.Count(r => r.ResultStatus == DomainStatuses.StudentResult.Pass);
            var govPR = allSvc.SelectMany(s => s.PoliceReports).ToList();
            var govResolved = govPR.Count(r => r.ReportStatus == DomainStatuses.PoliceReport.Resolved);
            var govAmb = allSvc.SelectMany(s => s.AmbulanceIncidents).ToList();
            var (govAvgResp, _, _, _) = AnalyticsCalculator.ComputeAmbulanceResponseStats(govAmb.Select(a => (a.IncidentStatus, a.ResponseTimeMinutes)));
            var hCount = allInst.Count(i => i.InstitutionType.TypeName.Contains("Hospital", StringComparison.OrdinalIgnoreCase));
            var schCount = allInst.Count(i => (i.InstitutionType.TypeName.Contains("School", StringComparison.OrdinalIgnoreCase) || i.InstitutionType.TypeName.Contains("University", StringComparison.OrdinalIgnoreCase)) && !i.InstitutionType.TypeName.Contains("Hospital", StringComparison.OrdinalIgnoreCase));
            var polCount = allInst.Count(i => i.InstitutionType.TypeName.Contains("Police", StringComparison.OrdinalIgnoreCase));
            var ambCount = allInst.Count(i => i.InstitutionType.TypeName.Contains("Ambulance", StringComparison.OrdinalIgnoreCase));
            return new GovernorateOverviewRowDto(g.GovernorateId, g.GovernorateName,
                latestPop?.PopulationYear, latestPop?.PopulationCount,
                allInst.Count, hCount, schCount, polCount, ambCount, allSvc.Count,
                AnalyticsCalculator.Per100k(allInst.Count, latestPop?.PopulationCount),
                AnalyticsCalculator.Per100k(hCount, latestPop?.PopulationCount),
                AnalyticsCalculator.Per100k(schCount, latestPop?.PopulationCount),
                gsr, AnalyticsCalculator.SafePercentage(govPassed, govResults.Count),
                AnalyticsCalculator.SafePercentage(govResolved, govPR.Count),
                govAvgResp);
        }).OrderBy(x => x.GovernorateName).ToList();

        // Performance trends (empty placeholder or calculated)
        var trends = new List<NationalTrendPointDto>();

        return new NationalDashboardDto(totalGov, totalAreas, totalInst, hospitals, schools, police, ambulance, other,
            totalSvcTypes, totalSvcAssignments, totalPop, popRefYear,
            AnalyticsCalculator.Per100k(totalInst, totalPop > 0 ? (int?)Math.Min(totalPop, int.MaxValue) : null),
            surgeries.Count, surgClassified, surgSuccessRate, surgFailureRate,
            totalResults, AnalyticsCalculator.SafePercentage(passedCount, totalResults),
            AnalyticsCalculator.SafePercentage(totalResults - passedCount, totalResults),
            totalPolice, AnalyticsCalculator.SafePercentage(await _db.PoliceReports.CountAsync(r => r.ReportStatus == DomainStatuses.PoliceReport.Resolved, ct), totalPolice),
            ambData.Count, avgResp,
            instDistribution, svcAvailDtos, govSummaryDtos, trends);
    }

    public async Task<GovernorateComparisonReportDto> CompareGovernoratesAsync(GovernorateComparisonQuery query, CancellationToken ct = default)
    {
        if (!query.GovernorateIds.Any())
            throw new Domain.Exceptions.DomainValidationException("At least one governorate ID is required.");

        var govs = await _db.Governorates
            .Include(g => g.Areas).ThenInclude(a => a.Institutions).ThenInclude(i => i.InstitutionType)
            .Include(g => g.Areas).ThenInclude(a => a.Institutions).ThenInclude(i => i.InstitutionServices).ThenInclude(s => s.Surgeries).ThenInclude(s => s.SurgeryOutcome)
            .Include(g => g.Areas).ThenInclude(a => a.Institutions).ThenInclude(i => i.InstitutionServices).ThenInclude(s => s.AmbulanceIncidents)
            .Include(g => g.Areas).ThenInclude(a => a.Institutions).ThenInclude(i => i.InstitutionServices).ThenInclude(s => s.PoliceReports)
            .Include(g => g.Areas).ThenInclude(a => a.Institutions).ThenInclude(i => i.InstitutionServices).ThenInclude(s => s.ServiceType)
            .Include(g => g.Areas).ThenInclude(a => a.Institutions).ThenInclude(i => i.Students).ThenInclude(s => s.StudentResults)
            .Include(g => g.Populations)
            .Where(g => query.GovernorateIds.Contains(g.GovernorateId))
            .ToListAsync(ct);

        var items = govs.Select(g =>
        {
            var popYear = query.PopulationYear;
            var latestPop = popYear.HasValue
                ? g.Populations.FirstOrDefault(p => p.PopulationYear == popYear.Value)
                : g.Populations.OrderByDescending(p => p.PopulationYear).FirstOrDefault();

            var allInst = g.Areas.SelectMany(a => a.Institutions).ToList();
            var allSvc = allInst.SelectMany(i => i.InstitutionServices).ToList();
            var hCount = allInst.Count(i => i.InstitutionType.TypeName.Contains("Hospital", StringComparison.OrdinalIgnoreCase));
            var schCount = allInst.Count(i => (i.InstitutionType.TypeName.Contains("School", StringComparison.OrdinalIgnoreCase) || i.InstitutionType.TypeName.Contains("University", StringComparison.OrdinalIgnoreCase)) && !i.InstitutionType.TypeName.Contains("Hospital", StringComparison.OrdinalIgnoreCase));
            var polCount = allInst.Count(i => i.InstitutionType.TypeName.Contains("Police", StringComparison.OrdinalIgnoreCase));
            var ambCount = allInst.Count(i => i.InstitutionType.TypeName.Contains("Ambulance", StringComparison.OrdinalIgnoreCase));

            var surgQ = allSvc.SelectMany(s => s.Surgeries).AsEnumerable();
            if (query.StartDate.HasValue) surgQ = surgQ.Where(s => s.SurgeryDate >= query.StartDate.Value);
            if (query.EndDate.HasValue) surgQ = surgQ.Where(s => s.SurgeryDate <= query.EndDate.Value);
            var surgeries = surgQ.ToList();
            var gs = surgeries.Count(s => s.SurgeryOutcome.OutcomeName.Equals("Successful", StringComparison.OrdinalIgnoreCase));
            var gu = surgeries.Count(s => s.SurgeryOutcome.OutcomeName.Equals("Unsuccessful", StringComparison.OrdinalIgnoreCase));
            var (gsr, _, gc) = AnalyticsCalculator.ComputeSurgicalRates(gs, gu);

            var studentsWithResults = allInst.SelectMany(i => i.Students)
                .Where(s => query.AcademicYearId == null || s.StudentResults.Any(r => r.AcademicYearId == query.AcademicYearId.Value));
            var results = studentsWithResults.SelectMany(s =>
                query.AcademicYearId.HasValue
                    ? s.StudentResults.Where(r => r.AcademicYearId == query.AcademicYearId.Value)
                    : s.StudentResults).ToList();
            var passed = results.Count(r => r.ResultStatus == DomainStatuses.StudentResult.Pass);

            var policeQ = allSvc.SelectMany(s => s.PoliceReports).AsEnumerable();
            if (query.StartDate.HasValue) policeQ = policeQ.Where(r => r.ReportDate >= query.StartDate.Value);
            if (query.EndDate.HasValue) policeQ = policeQ.Where(r => r.ReportDate <= query.EndDate.Value);
            var policeList = policeQ.ToList();
            var resolved = policeList.Count(r => r.ReportStatus == DomainStatuses.PoliceReport.Resolved);

            var ambQ2 = allSvc.SelectMany(s => s.AmbulanceIncidents).AsEnumerable();
            if (query.StartDate.HasValue) ambQ2 = ambQ2.Where(a => a.IncidentDate >= query.StartDate.Value);
            if (query.EndDate.HasValue) ambQ2 = ambQ2.Where(a => a.IncidentDate <= query.EndDate.Value);
            var ambList = ambQ2.ToList();
            var (avgR, _, _, _) = AnalyticsCalculator.ComputeAmbulanceResponseStats(ambList.Select(a => (a.IncidentStatus, a.ResponseTimeMinutes)));

            var hcSvc = allSvc.Count(s => s.ServiceType.ServiceCategory?.Equals("Healthcare", StringComparison.OrdinalIgnoreCase) == true);
            var eduSvc = allSvc.Count(s => s.ServiceType.ServiceCategory?.Equals("Education", StringComparison.OrdinalIgnoreCase) == true);
            var secSvc = allSvc.Count(s => s.ServiceType.ServiceCategory?.Equals("Security", StringComparison.OrdinalIgnoreCase) == true);
            var ambSvc = allSvc.Count(s => s.ServiceType.ServiceCategory?.Equals("Ambulance", StringComparison.OrdinalIgnoreCase) == true);

            // Data completeness
            var popOk = latestPop != null ? 1 : 0;
            var surgOk = surgeries.Count > 0 ? 1 : 0;
            var eduOk = results.Count > 0 ? 1 : 0;
            var polOk = policeList.Count > 0 ? 1 : 0;
            var ambOk = ambList.Count > 0 ? 1 : 0;
            var completeness = (popOk + surgOk + eduOk + polOk + ambOk) * 20m;

            return new GovernorateComparisonItemDto(g.GovernorateId, g.GovernorateName,
                latestPop?.PopulationYear, latestPop?.PopulationCount, latestPop != null,
                hCount, schCount, polCount, ambCount, allInst.Count,
                hcSvc, eduSvc, secSvc, ambSvc,
                AnalyticsCalculator.Per100k(hCount, latestPop?.PopulationCount),
                AnalyticsCalculator.Per100k(schCount, latestPop?.PopulationCount),
                AnalyticsCalculator.Per100k(polCount, latestPop?.PopulationCount),
                AnalyticsCalculator.Per100k(ambCount, latestPop?.PopulationCount),
                surgeries.Count, gc,
                AnalyticsCalculator.SafeRatio(surgeries.Count, hCount),
                gsr,
                schCount, studentsWithResults.Count(),
                AnalyticsCalculator.SafeRatio(studentsWithResults.Count(), schCount),
                AnalyticsCalculator.SafePercentage(passed, results.Count),
                policeList.Count,
                AnalyticsCalculator.Per100k(policeList.Count, latestPop?.PopulationCount),
                AnalyticsCalculator.SafePercentage(resolved, policeList.Count),
                ambList.Count,
                AnalyticsCalculator.Per100k(ambList.Count, latestPop?.PopulationCount),
                avgR,
                AnalyticsCalculator.SafePercentage(ambList.Count(a => a.IncidentStatus == DomainStatuses.AmbulanceIncident.Completed), ambList.Count),
                completeness);
        }).OrderBy(x => x.GovernorateName).ToList();

        // Identify gaps
        var gaps = new List<EqualityGapAlertDto>();
        if (items.Count >= 2)
        {
            var avgInst = (decimal)items.Average(x => x.TotalInstitutions);
            foreach (var item in items.Where(x => (decimal)x.TotalInstitutions < avgInst * 0.75m))
                gaps.Add(new EqualityGapAlertDto(item.GovernorateId, item.GovernorateName, "Infrastructure", "Total Institutions",
                    item.TotalInstitutions, avgInst, Math.Round((avgInst - item.TotalInstitutions) / avgInst * 100m, 2), "High"));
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

    public async Task<IReadOnlyList<InstitutionComparisonItemDto>> CompareInstitutionsAsync(InstitutionComparisonQuery query, CancellationToken ct = default)
    {
        var institutions = await _db.Institutions
            .Include(i => i.InstitutionType)
            .Include(i => i.Area).ThenInclude(a => a.Governorate)
            .Include(i => i.InstitutionServices).ThenInclude(s => s.Surgeries).ThenInclude(s => s.SurgeryOutcome)
            .Include(i => i.InstitutionServices).ThenInclude(s => s.AmbulanceIncidents)
            .Include(i => i.InstitutionServices).ThenInclude(s => s.PoliceReports)
            .Include(i => i.InstitutionServices).ThenInclude(s => s.StatisticalRecords)
            .Include(i => i.Students).ThenInclude(s => s.StudentResults)
            .Where(i => query.InstitutionIds.Contains(i.InstitutionId)
                        || (query.InstitutionIds.Count == 0 && i.InstitutionTypeId == query.InstitutionTypeId))
            .ToListAsync(ct);

        return institutions.Select(inst =>
        {
            var allSvc = inst.InstitutionServices.ToList();
            var sector = InstitutionCompatibilityPolicy.GetSector(inst.InstitutionType.TypeName);

            // Primary metric depends on sector
            int primaryCount = 0; decimal? primaryRate = null; string primaryLabel = ""; string primaryUnit = "";
            if (sector == InstitutionSector.Healthcare)
            {
                var surgQ = allSvc.SelectMany(s => s.Surgeries).AsEnumerable();
                if (query.StartDate.HasValue) surgQ = surgQ.Where(s => s.SurgeryDate >= query.StartDate.Value);
                if (query.EndDate.HasValue) surgQ = surgQ.Where(s => s.SurgeryDate <= query.EndDate.Value);
                var surgList = surgQ.ToList();
                primaryCount = surgList.Count;
                var gs = surgList.Count(s => s.SurgeryOutcome.OutcomeName.Equals("Successful", StringComparison.OrdinalIgnoreCase));
                var gu = surgList.Count(s => s.SurgeryOutcome.OutcomeName.Equals("Unsuccessful", StringComparison.OrdinalIgnoreCase));
                (primaryRate, _, _) = AnalyticsCalculator.ComputeSurgicalRates(gs, gu);
                primaryLabel = "Surgical Success Rate"; primaryUnit = "%";
            }
            else if (sector == InstitutionSector.Education)
            {
                var resQ = inst.Students.SelectMany(s => s.StudentResults).AsEnumerable();
                if (query.AcademicYearId.HasValue) resQ = resQ.Where(r => r.AcademicYearId == query.AcademicYearId.Value);
                var resList = resQ.ToList();
                primaryCount = resList.Count;
                var passed = resList.Count(r => r.ResultStatus == DomainStatuses.StudentResult.Pass);
                primaryRate = AnalyticsCalculator.SafePercentage(passed, resList.Count);
                primaryLabel = "Pass Rate"; primaryUnit = "%";
            }
            else if (sector == InstitutionSector.Police)
            {
                var polQ = allSvc.SelectMany(s => s.PoliceReports).AsEnumerable();
                if (query.StartDate.HasValue) polQ = polQ.Where(r => r.ReportDate >= query.StartDate.Value);
                if (query.EndDate.HasValue) polQ = polQ.Where(r => r.ReportDate <= query.EndDate.Value);
                var polList = polQ.ToList();
                primaryCount = polList.Count;
                var resolved = polList.Count(r => r.ReportStatus == DomainStatuses.PoliceReport.Resolved);
                primaryRate = AnalyticsCalculator.SafePercentage(resolved, polList.Count);
                primaryLabel = "Resolution Rate"; primaryUnit = "%";
            }
            else if (sector == InstitutionSector.Ambulance)
            {
                var ambQ = allSvc.SelectMany(s => s.AmbulanceIncidents).AsEnumerable();
                if (query.StartDate.HasValue) ambQ = ambQ.Where(a => a.IncidentDate >= query.StartDate.Value);
                if (query.EndDate.HasValue) ambQ = ambQ.Where(a => a.IncidentDate <= query.EndDate.Value);
                var ambList = ambQ.ToList();
                primaryCount = ambList.Count;
                var (avg, _, _, _) = AnalyticsCalculator.ComputeAmbulanceResponseStats(ambList.Select(a => (a.IncidentStatus, a.ResponseTimeMinutes)));
                primaryRate = avg;
                primaryLabel = "Avg Response Time"; primaryUnit = "min";
            }

            return new InstitutionComparisonItemDto(inst.InstitutionId, inst.InstitutionName, inst.InstitutionType.TypeName,
                sector.ToString(), inst.Area.Governorate.GovernorateName, inst.Area.AreaName,
                allSvc.Count, primaryCount, primaryRate, primaryLabel, primaryUnit);
        }).OrderBy(x => x.GovernorateName).ThenBy(x => x.InstitutionName).ToList();
    }

    public async Task<IReadOnlyList<PeriodComparisonItemDto>> ComparePeriodsAsync(int? governorateId, CancellationToken ct = default)
    {
        var periods = await _db.ReportingPeriods
            .Include(p => p.StatisticalRecords).ThenInclude(r => r.InstitutionService).ThenInclude(isvc => isvc.Institution).ThenInclude(i => i.Area)
            .OrderBy(p => p.StartDate)
            .ToListAsync(ct);

        return periods.Select(p =>
        {
            var records = p.StatisticalRecords.AsEnumerable();
            if (governorateId.HasValue)
                records = records.Where(r => r.InstitutionService.Institution.Area.GovernorateId == governorateId.Value);
            var recList = records.ToList();
            var avgVal = recList.Count > 0 ? (decimal?)Math.Round(recList.Average(r => (double)r.MetricValue), 2) : null;

            return new PeriodComparisonItemDto(p.PeriodId, p.PeriodName, p.StartDate, p.EndDate, recList.Count, avgVal, 0, null, 0, null, 0, null);
        }).ToList();
    }
}

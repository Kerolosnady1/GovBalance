using System.Globalization;
using System.Text;
using ClosedXML.Excel;
using CsvHelper;
using GovBalance.Application.DTOs.Dashboard;
using GovBalance.Application.Interfaces;
using GovBalance.Domain.Constants;
using GovBalance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace GovBalance.Infrastructure.Services;

public class ReportExportService : IReportExportService
{
    private readonly GovBalanceDbContext _db;

    static ReportExportService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public ReportExportService(GovBalanceDbContext db)
    {
        _db = db;
    }

    public async Task<ExportedFileResult> ExportAsync(ReportExportQuery query, CancellationToken cancellationToken = default)
    {
        var reportType = query.ReportType?.ToLowerInvariant() ?? "governorate";
        var format = query.Format?.ToLowerInvariant() ?? "pdf";

        var (title, headers, rows) = await FetchReportDataAsync(reportType, query, cancellationToken);

        var timestamp = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");
        var baseFileName = $"GovBalance_{reportType}_{timestamp}";

        return format switch
        {
            "xlsx" or "excel" => GenerateExcel(title, headers, rows, $"{baseFileName}.xlsx"),
            "csv" => GenerateCsv(headers, rows, $"{baseFileName}.csv"),
            _ => GeneratePdf(title, headers, rows, $"{baseFileName}.pdf")
        };
    }

    private async Task<(string Title, List<string> Headers, List<List<string>> Rows)> FetchReportDataAsync(
        string reportType, ReportExportQuery query, CancellationToken ct)
    {
        switch (reportType)
        {
            case "institution":
            {
                var q = _db.Institutions
                    .Include(i => i.Area).ThenInclude(a => a.Governorate)
                    .Include(i => i.InstitutionType)
                    .Include(i => i.InstitutionServices)
                    .AsQueryable();

                if (query.GovernorateId.HasValue)
                    q = q.Where(i => i.Area.GovernorateId == query.GovernorateId.Value);
                if (query.InstitutionTypeId.HasValue)
                    q = q.Where(i => i.InstitutionTypeId == query.InstitutionTypeId.Value);

                var items = await q.OrderBy(i => i.InstitutionName).ToListAsync(ct);
                var headers = new List<string> { "ID", "Name", "Type", "Governorate", "Area", "Address", "Established", "Services Count" };
                var rows = items.Select(i => new List<string>
                {
                    i.InstitutionId.ToString(),
                    i.InstitutionName,
                    i.InstitutionType.TypeName,
                    i.Area.Governorate.GovernorateName,
                    i.Area.AreaName,
                    i.Address,
                    i.EstablishmentDate.ToString("yyyy-MM-dd"),
                    i.InstitutionServices.Count.ToString()
                }).ToList();

                return ("Institutions Directory Report", headers, rows);
            }

            case "healthcare":
            {
                var q = _db.Surgeries
                    .Include(s => s.InstitutionService).ThenInclude(isvc => isvc.Institution).ThenInclude(i => i.Area).ThenInclude(a => a.Governorate)
                    .Include(s => s.SurgeryType)
                    .Include(s => s.SurgeryOutcome)
                    .AsQueryable();

                if (query.GovernorateId.HasValue)
                    q = q.Where(s => s.InstitutionService.Institution.Area.GovernorateId == query.GovernorateId.Value);
                if (query.StartDate.HasValue)
                    q = q.Where(s => s.SurgeryDate >= query.StartDate.Value);
                if (query.EndDate.HasValue)
                    q = q.Where(s => s.SurgeryDate <= query.EndDate.Value);

                var items = await q.OrderByDescending(s => s.SurgeryDate).ToListAsync(ct);
                var headers = new List<string> { "ID", "Date", "Hospital", "Governorate", "Surgery Type", "Outcome", "Is Classified" };
                var rows = items.Select(s => new List<string>
                {
                    s.SurgeryId.ToString(),
                    s.SurgeryDate.ToString("yyyy-MM-dd"),
                    s.InstitutionService.Institution.InstitutionName,
                    s.InstitutionService.Institution.Area.Governorate.GovernorateName,
                    s.SurgeryType.SurgeryTypeName,
                    s.SurgeryOutcome.OutcomeName,
                    DomainStatuses.SurgeryOutcome.IsClassified(s.SurgeryOutcome.OutcomeName) ? "Yes" : "No"
                }).ToList();

                return ("Healthcare & Surgeries Activity Report", headers, rows);
            }

            case "education":
            {
                var q = _db.StudentResults
                    .Include(r => r.Student).ThenInclude(s => s.Institution).ThenInclude(i => i.Area).ThenInclude(a => a.Governorate)
                    .Include(r => r.AcademicYear)
                    .AsQueryable();

                if (query.GovernorateId.HasValue)
                    q = q.Where(r => r.Student.Institution.Area.GovernorateId == query.GovernorateId.Value);
                if (query.AcademicYearId.HasValue)
                    q = q.Where(r => r.AcademicYearId == query.AcademicYearId.Value);

                var items = await q.OrderByDescending(r => r.AcademicYear.StartDate).ThenBy(r => r.Student.StudentName).ToListAsync(ct);
                var headers = new List<string> { "Result ID", "Student Code", "Student Name", "School", "Governorate", "Academic Year", "Score", "Status" };
                var rows = items.Select(r => new List<string>
                {
                    r.StudentResultId.ToString(),
                    r.Student.StudentCode,
                    r.Student.StudentName,
                    r.Student.Institution.InstitutionName,
                    r.Student.Institution.Area.Governorate.GovernorateName,
                    r.AcademicYear.YearName,
                    r.TotalScore.ToString("F2"),
                    r.ResultStatus
                }).ToList();

                return ("Educational Results & Performance Report", headers, rows);
            }

            case "police":
            {
                var q = _db.PoliceReports
                    .Include(r => r.InstitutionService).ThenInclude(isvc => isvc.Institution).ThenInclude(i => i.Area).ThenInclude(a => a.Governorate)
                    .AsQueryable();

                if (query.GovernorateId.HasValue)
                    q = q.Where(r => r.InstitutionService.Institution.Area.GovernorateId == query.GovernorateId.Value);
                if (query.StartDate.HasValue)
                    q = q.Where(r => r.ReportDate >= query.StartDate.Value);
                if (query.EndDate.HasValue)
                    q = q.Where(r => r.ReportDate <= query.EndDate.Value);

                var items = await q.OrderByDescending(r => r.ReportDate).ToListAsync(ct);
                var headers = new List<string> { "Report ID", "Date", "Police Station", "Governorate", "Category", "Status" };
                var rows = items.Select(r => new List<string>
                {
                    r.PoliceReportId.ToString(),
                    r.ReportDate.ToString("yyyy-MM-dd"),
                    r.InstitutionService.Institution.InstitutionName,
                    r.InstitutionService.Institution.Area.Governorate.GovernorateName,
                    r.ReportCategory,
                    r.ReportStatus
                }).ToList();

                return ("Police Reports & Public Security Activity", headers, rows);
            }

            case "ambulance":
            {
                var q = _db.AmbulanceIncidents
                    .Include(i => i.InstitutionService).ThenInclude(isvc => isvc.Institution).ThenInclude(inst => inst.Area).ThenInclude(a => a.Governorate)
                    .AsQueryable();

                if (query.GovernorateId.HasValue)
                    q = q.Where(i => i.InstitutionService.Institution.Area.GovernorateId == query.GovernorateId.Value);
                if (query.StartDate.HasValue)
                    q = q.Where(i => i.IncidentDate >= query.StartDate.Value);
                if (query.EndDate.HasValue)
                    q = q.Where(i => i.IncidentDate <= query.EndDate.Value);

                var items = await q.OrderByDescending(i => i.IncidentDate).ToListAsync(ct);
                var headers = new List<string> { "Incident ID", "Date", "Center", "Governorate", "Type", "Status", "Response (min)" };
                var rows = items.Select(i => new List<string>
                {
                    i.IncidentId.ToString(),
                    i.IncidentDate.ToString("yyyy-MM-dd"),
                    i.InstitutionService.Institution.InstitutionName,
                    i.InstitutionService.Institution.Area.Governorate.GovernorateName,
                    i.IncidentType,
                    i.IncidentStatus,
                    i.ResponseTimeMinutes?.ToString("F1") ?? "N/A"
                }).ToList();

                return ("Emergency Medical & Ambulance Incident Response Report", headers, rows);
            }

            case "governorate":
            default:
            {
                var govs = await _db.Governorates
                    .Include(g => g.Areas).ThenInclude(a => a.Institutions)
                    .Include(g => g.Populations)
                    .OrderBy(g => g.GovernorateName)
                    .ToListAsync(ct);

                var headers = new List<string> { "Governorate ID", "Name", "Areas", "Institutions", "Latest Population Year", "Population Count" };
                var rows = govs.Select(g =>
                {
                    var pop = g.Populations.OrderByDescending(p => p.PopulationYear).FirstOrDefault();
                    return new List<string>
                    {
                        g.GovernorateId.ToString(),
                        g.GovernorateName,
                        g.Areas.Count.ToString(),
                        g.Areas.Sum(a => a.Institutions.Count).ToString(),
                        pop?.PopulationYear.ToString() ?? "N/A",
                        pop?.PopulationCount.ToString("N0") ?? "N/A"
                    };
                }).ToList();

                return ("National Governorates Summary Report", headers, rows);
            }
        }
    }

    private static ExportedFileResult GeneratePdf(string title, List<string> headers, List<List<string>> rows, string fileName)
    {
        var doc = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(1.5f, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(9).FontFamily(Fonts.Arial));

                page.Header().Row(row =>
                {
                    row.RelativeItem().Column(col =>
                    {
                        col.Item().Text("GovBalance - National Equality & Services Monitoring")
                            .FontSize(14).SemiBold().FontColor(Colors.Blue.Darken2);
                        col.Item().Text(title).FontSize(11).Bold().FontColor(Colors.Grey.Darken3);
                        col.Item().Text($"Generated: {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC | Total Records: {rows.Count}")
                            .FontSize(8).FontColor(Colors.Grey.Medium);
                    });
                });

                page.Content().PaddingVertical(10).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        for (int i = 0; i < headers.Count; i++)
                            columns.RelativeColumn();
                    });

                    table.Header(header =>
                    {
                        foreach (var h in headers)
                        {
                            header.Cell().Background(Colors.Blue.Darken2).Padding(4)
                                .Text(h).FontColor(Colors.White).SemiBold().FontSize(8);
                        }
                    });

                    for (int r = 0; r < rows.Count; r++)
                    {
                        var bg = r % 2 == 0 ? Colors.White : Colors.Grey.Lighten4;
                        foreach (var cellVal in rows[r])
                        {
                            table.Cell().Background(bg).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4)
                                .Text(cellVal).FontSize(8);
                        }
                    }
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("Page ");
                    x.CurrentPageNumber();
                    x.Span(" of ");
                    x.TotalPages();
                });
            });
        });

        var bytes = doc.GeneratePdf();
        return new ExportedFileResult(bytes, "application/pdf", fileName);
    }

    private static ExportedFileResult GenerateExcel(string title, List<string> headers, List<List<string>> rows, string fileName)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Data");

        worksheet.Cell(1, 1).Value = title;
        worksheet.Cell(1, 1).Style.Font.Bold = true;
        worksheet.Cell(1, 1).Style.Font.FontSize = 14;

        for (int col = 0; col < headers.Count; col++)
        {
            var cell = worksheet.Cell(3, col + 1);
            cell.Value = headers[col];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1E40AF");
            cell.Style.Font.FontColor = XLColor.White;
        }

        for (int r = 0; r < rows.Count; r++)
        {
            for (int c = 0; c < headers.Count; c++)
            {
                worksheet.Cell(r + 4, c + 1).Value = rows[r][c];
            }
        }

        worksheet.Columns().AdjustToContents();

        using var ms = new MemoryStream();
        workbook.SaveAs(ms);
        return new ExportedFileResult(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }

    private static ExportedFileResult GenerateCsv(List<string> headers, List<List<string>> rows, string fileName)
    {
        using var ms = new MemoryStream();
        using (var writer = new StreamWriter(ms, new UTF8Encoding(true)))
        using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
        {
            foreach (var h in headers)
                csv.WriteField(h);
            csv.NextRecord();

            foreach (var row in rows)
            {
                foreach (var cell in row)
                    csv.WriteField(cell);
                csv.NextRecord();
            }
        }

        return new ExportedFileResult(ms.ToArray(), "text/csv", fileName);
    }
}

namespace GovBalance.Domain.Entities;

public class PoliceReport
{
    public int PoliceReportId { get; set; }
    public DateOnly ReportDate { get; set; }
    public string ReportCategory { get; set; } = string.Empty;
    public string ReportStatus { get; set; } = string.Empty;
    public int InstitutionServiceId { get; set; }

    public InstitutionService InstitutionService { get; set; } = null!;
}

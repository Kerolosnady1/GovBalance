namespace GovBalance.Domain.Entities;

public class ReportingPeriod
{
    public int PeriodId { get; set; }
    public string PeriodName { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public ICollection<StatisticalRecord> StatisticalRecords { get; set; } = new List<StatisticalRecord>();
}

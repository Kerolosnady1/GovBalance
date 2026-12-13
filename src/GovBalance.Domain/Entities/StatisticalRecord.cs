namespace GovBalance.Domain.Entities;

public class StatisticalRecord
{
    public int RecordId { get; set; }
    public decimal MetricValue { get; set; }
    public int InstitutionServiceId { get; set; }
    public int MetricId { get; set; }
    public int PeriodId { get; set; }

    public InstitutionService InstitutionService { get; set; } = null!;
    public PerformanceMetric PerformanceMetric { get; set; } = null!;
    public ReportingPeriod ReportingPeriod { get; set; } = null!;
}

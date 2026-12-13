namespace GovBalance.Domain.Entities;

public class PerformanceMetric
{
    public int MetricId { get; set; }
    public string MetricName { get; set; } = string.Empty;

    /// <summary>
    /// Maps to physical column Performance_Metric.Performance and is exposed as Description in API DTOs.
    /// </summary>
    public string? Description { get; set; }

    public string UnitOfMeasure { get; set; } = string.Empty;

    public ICollection<StatisticalRecord> StatisticalRecords { get; set; } = new List<StatisticalRecord>();
}

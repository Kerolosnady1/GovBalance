namespace GovBalance.Domain.Entities;

public class InstitutionService
{
    public int InstitutionServiceId { get; set; }
    public int InstitutionId { get; set; }
    public int ServiceTypeId { get; set; }

    public Institution Institution { get; set; } = null!;
    public ServiceType ServiceType { get; set; } = null!;
    public ICollection<Surgery> Surgeries { get; set; } = new List<Surgery>();
    public ICollection<PoliceReport> PoliceReports { get; set; } = new List<PoliceReport>();
    public ICollection<AmbulanceIncident> AmbulanceIncidents { get; set; } = new List<AmbulanceIncident>();
    public ICollection<StatisticalRecord> StatisticalRecords { get; set; } = new List<StatisticalRecord>();
}

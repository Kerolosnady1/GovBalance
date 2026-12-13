namespace GovBalance.Domain.Entities;

public class AmbulanceIncident
{
    public int IncidentId { get; set; }
    public DateOnly IncidentDate { get; set; }
    public string IncidentType { get; set; } = string.Empty;
    public decimal? ResponseTimeMinutes { get; set; }
    public string IncidentStatus { get; set; } = string.Empty;
    public int InstitutionServiceId { get; set; }

    public InstitutionService InstitutionService { get; set; } = null!;
}

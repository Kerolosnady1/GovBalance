namespace GovBalance.Domain.Entities;

public class ServiceType
{
    public int ServiceTypeId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string ServiceCategory { get; set; } = string.Empty;
    public string? Description { get; set; }

    public ICollection<InstitutionService> InstitutionServices { get; set; } = new List<InstitutionService>();
}

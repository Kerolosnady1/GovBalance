namespace GovBalance.Domain.Entities;

public class Area
{
    public int AreaId { get; set; }
    public string AreaName { get; set; } = string.Empty;
    public int GovernorateId { get; set; }

    public Governorate Governorate { get; set; } = null!;
    public ICollection<Institution> Institutions { get; set; } = new List<Institution>();
}

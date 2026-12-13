namespace GovBalance.Domain.Entities;

public class Governorate
{
    public int GovernorateId { get; set; }
    public string GovernorateName { get; set; } = string.Empty;

    public ICollection<Area> Areas { get; set; } = new List<Area>();
    public ICollection<GovernoratePopulation> Populations { get; set; } = new List<GovernoratePopulation>();
}

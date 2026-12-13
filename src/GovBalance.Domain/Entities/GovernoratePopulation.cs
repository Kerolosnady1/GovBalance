namespace GovBalance.Domain.Entities;

public class GovernoratePopulation
{
    public int GovernorateId { get; set; }
    public int PopulationYear { get; set; }
    public int PopulationCount { get; set; }

    public Governorate Governorate { get; set; } = null!;
}

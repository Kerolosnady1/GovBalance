namespace GovBalance.Domain.Entities;

public class SurgeryOutcome
{
    public int OutcomeId { get; set; }
    public string OutcomeName { get; set; } = string.Empty;
    public string? Description { get; set; }

    public ICollection<Surgery> Surgeries { get; set; } = new List<Surgery>();
}

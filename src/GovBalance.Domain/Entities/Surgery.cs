namespace GovBalance.Domain.Entities;

public class Surgery
{
    public int SurgeryId { get; set; }
    public DateOnly SurgeryDate { get; set; }
    public int InstitutionServiceId { get; set; }
    public int SurgeryTypeId { get; set; }
    public int OutcomeId { get; set; }

    public InstitutionService InstitutionService { get; set; } = null!;
    public SurgeryType SurgeryType { get; set; } = null!;
    public SurgeryOutcome SurgeryOutcome { get; set; } = null!;
}

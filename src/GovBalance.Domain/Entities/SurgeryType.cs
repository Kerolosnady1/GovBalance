namespace GovBalance.Domain.Entities;

public class SurgeryType
{
    public int SurgeryTypeId { get; set; }
    public string SurgeryTypeName { get; set; } = string.Empty;

    public ICollection<Surgery> Surgeries { get; set; } = new List<Surgery>();
}

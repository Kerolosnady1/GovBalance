namespace GovBalance.Domain.Entities;

public class InstitutionType
{
    public int InstitutionTypeId { get; set; }
    public string TypeName { get; set; } = string.Empty;

    public ICollection<Institution> Institutions { get; set; } = new List<Institution>();
}

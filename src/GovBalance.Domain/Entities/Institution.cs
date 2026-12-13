namespace GovBalance.Domain.Entities;

public class Institution
{
    public int InstitutionId { get; set; }
    public string InstitutionName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public DateOnly EstablishmentDate { get; set; }
    public int AreaId { get; set; }
    public int InstitutionTypeId { get; set; }

    public Area Area { get; set; } = null!;
    public InstitutionType InstitutionType { get; set; } = null!;
    public ICollection<InstitutionService> InstitutionServices { get; set; } = new List<InstitutionService>();
    public ICollection<Student> Students { get; set; } = new List<Student>();
}

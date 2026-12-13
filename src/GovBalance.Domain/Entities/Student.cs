namespace GovBalance.Domain.Entities;

public class Student
{
    public int StudentId { get; set; }
    public string StudentCode { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public int InstitutionId { get; set; }

    public Institution Institution { get; set; } = null!;
    public ICollection<StudentResult> StudentResults { get; set; } = new List<StudentResult>();
}

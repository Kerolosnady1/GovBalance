namespace GovBalance.Domain.Entities;

public class StudentResult
{
    public int StudentResultId { get; set; }
    public decimal TotalScore { get; set; }
    public string ResultStatus { get; set; } = string.Empty;
    public int StudentId { get; set; }
    public int AcademicYearId { get; set; }

    public Student Student { get; set; } = null!;
    public AcademicYear AcademicYear { get; set; } = null!;
}

namespace GovBalance.Domain.Entities;

public class AcademicYear
{
    public int AcademicYearId { get; set; }
    public string YearName { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public ICollection<StudentResult> StudentResults { get; set; } = new List<StudentResult>();
}

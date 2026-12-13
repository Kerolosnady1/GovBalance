namespace GovBalance.Application.DTOs.Education;

public record AcademicYearDto(
    int AcademicYearId,
    string YearName,
    DateOnly StartDate,
    DateOnly EndDate,
    int ResultCount);

public record CreateAcademicYearRequest(string YearName, DateOnly StartDate, DateOnly EndDate);
public record UpdateAcademicYearRequest(string YearName, DateOnly StartDate, DateOnly EndDate);

public record StudentDto(
    int StudentId,
    string StudentCode,
    string StudentName,
    int InstitutionId,
    string InstitutionName,
    int GovernorateId,
    string GovernorateName,
    int ResultCount);

public record CreateStudentRequest(string StudentCode, string StudentName, int InstitutionId);
public record UpdateStudentRequest(string StudentCode, string StudentName, int InstitutionId);

public record StudentResultDto(
    int StudentResultId,
    int StudentId,
    string StudentCode,
    string StudentName,
    int InstitutionId,
    string InstitutionName,
    int GovernorateId,
    string GovernorateName,
    int AcademicYearId,
    string YearName,
    decimal TotalScore,
    decimal ApplicableMaxScore,
    decimal ApplicablePassingThreshold,
    string ResultStatus);

public record CreateStudentResultRequest(int StudentId, int AcademicYearId, decimal TotalScore);
public record UpdateStudentResultRequest(decimal TotalScore);

public class EducationFilterQuery : Common.PaginationQuery
{
    public int? GovernorateId { get; set; }
    public int? InstitutionId { get; set; }
    public int? AcademicYearId { get; set; }
    public string? ResultStatus { get; set; }
}

public record TopStudentDto(
    int Rank,
    int StudentId,
    string StudentCode,
    string StudentName,
    int InstitutionId,
    string SchoolName,
    int GovernorateId,
    string GovernorateName,
    int AcademicYearId,
    string YearName,
    decimal TotalScore,
    decimal ApplicableMaxScore,
    decimal ScorePercentage,
    string ResultStatus);

public record SchoolEducationSummaryDto(
    int InstitutionId,
    string SchoolName,
    int GovernorateId,
    string GovernorateName,
    int TotalStudentsWithResults,
    int PassedStudents,
    int FailedStudents,
    decimal? AverageScore,
    decimal? PassPercentage,
    decimal? FailurePercentage);

public record GovernorateEducationSummaryDto(
    int GovernorateId,
    string GovernorateName,
    int SchoolCount,
    int TotalStudentsWithResults,
    int PassedStudents,
    int FailedStudents,
    decimal? AverageScore,
    decimal? PassPercentage,
    decimal? FailurePercentage);

public record AcademicYearComparisonDto(
    int AcademicYearId,
    string YearName,
    int TotalResults,
    int PassedStudents,
    int FailedStudents,
    decimal? AverageScore,
    decimal? PassPercentage);

public record EducationAnalyticsDto(
    int TotalRegisteredStudents,
    int TotalEvaluatedStudents,
    int PassedStudents,
    int FailedStudents,
    decimal? PassPercentage,
    decimal? FailurePercentage,
    decimal? AverageScore,
    decimal DefaultMaxScore,
    decimal DefaultPassingThreshold,
    IReadOnlyList<TopStudentDto> TopStudents,
    IReadOnlyList<SchoolEducationSummaryDto> BySchool,
    IReadOnlyList<GovernorateEducationSummaryDto> ByGovernorate,
    IReadOnlyList<AcademicYearComparisonDto> ByAcademicYear);

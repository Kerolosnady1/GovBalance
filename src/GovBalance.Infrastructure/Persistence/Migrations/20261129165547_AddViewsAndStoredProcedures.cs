using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GovBalance.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddViewsAndStoredProcedures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE OR ALTER VIEW dbo.vw_InstitutionHierarchy
                AS
                SELECT
                    i.Ins_ID AS InstitutionId,
                    i.Ins_Name AS InstitutionName,
                    i.Address AS Address,
                    i.Establishment_Date AS EstablishmentDate,
                    i.Area_ID AS AreaId,
                    a.A_Name AS AreaName,
                    g.G_id AS GovernorateId,
                    g.G_Name AS GovernorateName,
                    i.InstitutionTypeID AS InstitutionTypeId,
                    it.Ins_T_Name AS InstitutionTypeName
                FROM dbo.Institution i
                INNER JOIN dbo.Area a ON i.Area_ID = a.Area_ID
                INNER JOIN dbo.Governorate g ON a.G_id = g.G_id
                INNER JOIN dbo.Institution_Type it ON i.InstitutionTypeID = it.Ins_T_ID;
                """);

            migrationBuilder.Sql("""
                CREATE OR ALTER VIEW dbo.vw_GovernorateLatestPopulation
                AS
                WITH RankedPop AS (
                    SELECT
                        G_id AS GovernorateId,
                        Population_Year AS PopulationYear,
                        Population_Count AS PopulationCount,
                        ROW_NUMBER() OVER (PARTITION BY G_id ORDER BY Population_Year DESC) AS RowNum
                    FROM dbo.Governorate_Population
                )
                SELECT
                    GovernorateId,
                    PopulationYear,
                    PopulationCount
                FROM RankedPop
                WHERE RowNum = 1;
                """);

            migrationBuilder.Sql("""
                CREATE OR ALTER VIEW dbo.vw_GovernorateEqualitySummary
                AS
                WITH InstCounts AS (
                    SELECT
                        a.G_id AS GovernorateId,
                        COUNT(DISTINCT i.Ins_ID) AS TotalInstitutions,
                        SUM(CASE WHEN LOWER(it.Ins_T_Name) LIKE '%hospital%' OR LOWER(it.Ins_T_Name) LIKE '%clinic%' OR LOWER(it.Ins_T_Name) LIKE '%medical%' THEN 1 ELSE 0 END) AS HospitalsCount,
                        SUM(CASE WHEN LOWER(it.Ins_T_Name) LIKE '%school%' OR LOWER(it.Ins_T_Name) LIKE '%university%' OR LOWER(it.Ins_T_Name) LIKE '%academy%' OR LOWER(it.Ins_T_Name) LIKE '%college%' THEN 1 ELSE 0 END) AS SchoolsCount,
                        SUM(CASE WHEN LOWER(it.Ins_T_Name) LIKE '%police%' OR LOWER(it.Ins_T_Name) LIKE '%security%' THEN 1 ELSE 0 END) AS PoliceStationsCount,
                        SUM(CASE WHEN LOWER(it.Ins_T_Name) LIKE '%ambulance%' OR LOWER(it.Ins_T_Name) LIKE '%dispatch%' OR LOWER(it.Ins_T_Name) LIKE '%ems%' THEN 1 ELSE 0 END) AS AmbulanceCentersCount
                    FROM dbo.Institution i
                    INNER JOIN dbo.Area a ON i.Area_ID = a.Area_ID
                    INNER JOIN dbo.Institution_Type it ON i.InstitutionTypeID = it.Ins_T_ID
                    GROUP BY a.G_id
                ),
                SurgStats AS (
                    SELECT
                        a.G_id AS GovernorateId,
                        COUNT(*) AS TotalSurgeries,
                        SUM(CASE WHEN so.OutcomeName = 'Successful' THEN 1 ELSE 0 END) AS SuccessfulSurgeries,
                        SUM(CASE WHEN so.OutcomeName = 'Unsuccessful' THEN 1 ELSE 0 END) AS UnsuccessfulSurgeries
                    FROM dbo.Surgery s
                    INNER JOIN dbo.Surgery_Outcome so ON s.OutcomeID = so.OutcomeID
                    INNER JOIN dbo.Institution_service isrv ON s.Ins_S_ID = isrv.Ins_S_ID
                    INNER JOIN dbo.Institution i ON isrv.Ins_ID = i.Ins_ID
                    INNER JOIN dbo.Area a ON i.Area_ID = a.Area_ID
                    GROUP BY a.G_id
                ),
                EduStats AS (
                    SELECT
                        a.G_id AS GovernorateId,
                        COUNT(*) AS TotalStudentResults,
                        SUM(CASE WHEN sr.ResultStatus = 'Pass' THEN 1 ELSE 0 END) AS PassedStudents
                    FROM dbo.Student_Result sr
                    INNER JOIN dbo.Student st ON sr.Student_ID = st.Student_ID
                    INNER JOIN dbo.Institution i ON st.Ins_ID = i.Ins_ID
                    INNER JOIN dbo.Area a ON i.Area_ID = a.Area_ID
                    GROUP BY a.G_id
                ),
                PoliceStats AS (
                    SELECT
                        a.G_id AS GovernorateId,
                        COUNT(*) AS TotalPoliceReports,
                        SUM(CASE WHEN pr.ReportStatus = 'Resolved' THEN 1 ELSE 0 END) AS ResolvedReports
                    FROM dbo.Police_Report pr
                    INNER JOIN dbo.Institution_service isrv ON pr.Ins_S_ID = isrv.Ins_S_ID
                    INNER JOIN dbo.Institution i ON isrv.Ins_ID = i.Ins_ID
                    INNER JOIN dbo.Area a ON i.Area_ID = a.Area_ID
                    GROUP BY a.G_id
                ),
                AmbStats AS (
                    SELECT
                        a.G_id AS GovernorateId,
                        COUNT(*) AS TotalAmbulanceIncidents,
                        SUM(CASE WHEN ai.IncidentStatus = 'Completed' THEN 1 ELSE 0 END) AS CompletedIncidents,
                        CAST(AVG(CASE WHEN ai.IncidentStatus = 'Completed' AND ai.ResponseTime_Minutes IS NOT NULL THEN ai.ResponseTime_Minutes END) AS DECIMAL(10,2)) AS AvgResponseMinutes
                    FROM dbo.Ambulance_Incident ai
                    INNER JOIN dbo.Institution_service isrv ON ai.Ins_S_ID = isrv.Ins_S_ID
                    INNER JOIN dbo.Institution i ON isrv.Ins_ID = i.Ins_ID
                    INNER JOIN dbo.Area a ON i.Area_ID = a.Area_ID
                    GROUP BY a.G_id
                )
                SELECT
                    g.G_id AS GovernorateId,
                    g.G_Name AS GovernorateName,
                    lp.PopulationYear,
                    lp.PopulationCount,
                    ISNULL(ic.TotalInstitutions, 0) AS TotalInstitutions,
                    ISNULL(ic.HospitalsCount, 0) AS HospitalsCount,
                    ISNULL(ic.SchoolsCount, 0) AS SchoolsCount,
                    ISNULL(ic.PoliceStationsCount, 0) AS PoliceStationsCount,
                    ISNULL(ic.AmbulanceCentersCount, 0) AS AmbulanceCentersCount,
                    CAST(CASE WHEN ISNULL(lp.PopulationCount, 0) > 0 THEN ROUND(ISNULL(ic.TotalInstitutions, 0) * 100000.0 / lp.PopulationCount, 2) END AS DECIMAL(10,2)) AS InstitutionsPer100k,
                    CAST(CASE WHEN (ISNULL(ss.SuccessfulSurgeries, 0) + ISNULL(ss.UnsuccessfulSurgeries, 0)) > 0
                        THEN ROUND(ss.SuccessfulSurgeries * 100.0 / (ss.SuccessfulSurgeries + ss.UnsuccessfulSurgeries), 2) END AS DECIMAL(5,2)) AS SurgicalSuccessRate,
                    CAST(CASE WHEN ISNULL(es.TotalStudentResults, 0) > 0
                        THEN ROUND(es.PassedStudents * 100.0 / es.TotalStudentResults, 2) END AS DECIMAL(5,2)) AS EducationPassRate,
                    CAST(CASE WHEN ISNULL(ps.TotalPoliceReports, 0) > 0
                        THEN ROUND(ps.ResolvedReports * 100.0 / ps.TotalPoliceReports, 2) END AS DECIMAL(5,2)) AS PoliceResolutionRate,
                    ams.AvgResponseMinutes AS AvgAmbulanceResponseMinutes
                FROM dbo.Governorate g
                LEFT JOIN dbo.vw_GovernorateLatestPopulation lp ON g.G_id = lp.GovernorateId
                LEFT JOIN InstCounts ic ON g.G_id = ic.GovernorateId
                LEFT JOIN SurgStats ss ON g.G_id = ss.GovernorateId
                LEFT JOIN EduStats es ON g.G_id = es.GovernorateId
                LEFT JOIN PoliceStats ps ON g.G_id = ps.GovernorateId
                LEFT JOIN AmbStats ams ON g.G_id = ams.GovernorateId;
                """);

            migrationBuilder.Sql("""
                CREATE OR ALTER PROCEDURE dbo.sp_GetGovernorateComparison
                    @StartDate DATE = NULL,
                    @EndDate DATE = NULL,
                    @PopulationYear INT = NULL,
                    @AcademicYearId INT = NULL
                AS
                BEGIN
                    SET NOCOUNT ON;

                    WITH SelectedPop AS (
                        SELECT
                            gp.G_id AS GovernorateId,
                            gp.Population_Year AS PopulationYear,
                            gp.Population_Count AS PopulationCount
                        FROM dbo.Governorate_Population gp
                        WHERE (@PopulationYear IS NOT NULL AND gp.Population_Year = @PopulationYear)
                           OR (@PopulationYear IS NULL AND EXISTS (
                               SELECT 1
                               FROM dbo.vw_GovernorateLatestPopulation lp
                               WHERE lp.GovernorateId = gp.G_id AND lp.PopulationYear = gp.Population_Year
                           ))
                    ),
                    InstCounts AS (
                        SELECT
                            a.G_id AS GovernorateId,
                            COUNT(DISTINCT i.Ins_ID) AS TotalInstitutions,
                            SUM(CASE WHEN LOWER(it.Ins_T_Name) LIKE '%hospital%' OR LOWER(it.Ins_T_Name) LIKE '%clinic%' OR LOWER(it.Ins_T_Name) LIKE '%medical%' THEN 1 ELSE 0 END) AS HospitalsCount,
                            SUM(CASE WHEN LOWER(it.Ins_T_Name) LIKE '%school%' OR LOWER(it.Ins_T_Name) LIKE '%university%' OR LOWER(it.Ins_T_Name) LIKE '%academy%' OR LOWER(it.Ins_T_Name) LIKE '%college%' THEN 1 ELSE 0 END) AS SchoolsCount,
                            SUM(CASE WHEN LOWER(it.Ins_T_Name) LIKE '%police%' OR LOWER(it.Ins_T_Name) LIKE '%security%' THEN 1 ELSE 0 END) AS PoliceStationsCount,
                            SUM(CASE WHEN LOWER(it.Ins_T_Name) LIKE '%ambulance%' OR LOWER(it.Ins_T_Name) LIKE '%dispatch%' OR LOWER(it.Ins_T_Name) LIKE '%ems%' THEN 1 ELSE 0 END) AS AmbulanceCentersCount
                        FROM dbo.Institution i
                        INNER JOIN dbo.Area a ON i.Area_ID = a.Area_ID
                        INNER JOIN dbo.Institution_Type it ON i.InstitutionTypeID = it.Ins_T_ID
                        GROUP BY a.G_id
                    ),
                    SurgStats AS (
                        SELECT
                            a.G_id AS GovernorateId,
                            COUNT(*) AS TotalSurgeries,
                            SUM(CASE WHEN so.OutcomeName = 'Successful' THEN 1 ELSE 0 END) AS SuccessfulSurgeries,
                            SUM(CASE WHEN so.OutcomeName = 'Unsuccessful' THEN 1 ELSE 0 END) AS UnsuccessfulSurgeries
                        FROM dbo.Surgery s
                        INNER JOIN dbo.Surgery_Outcome so ON s.OutcomeID = so.OutcomeID
                        INNER JOIN dbo.Institution_service isrv ON s.Ins_S_ID = isrv.Ins_S_ID
                        INNER JOIN dbo.Institution i ON isrv.Ins_ID = i.Ins_ID
                        INNER JOIN dbo.Area a ON i.Area_ID = a.Area_ID
                        WHERE (@StartDate IS NULL OR s.SurgeryDate >= @StartDate)
                          AND (@EndDate IS NULL OR s.SurgeryDate <= @EndDate)
                        GROUP BY a.G_id
                    ),
                    EduStats AS (
                        SELECT
                            a.G_id AS GovernorateId,
                            COUNT(*) AS TotalStudentResults,
                            SUM(CASE WHEN sr.ResultStatus = 'Pass' THEN 1 ELSE 0 END) AS PassedStudents
                        FROM dbo.Student_Result sr
                        INNER JOIN dbo.Student st ON sr.Student_ID = st.Student_ID
                        INNER JOIN dbo.Institution i ON st.Ins_ID = i.Ins_ID
                        INNER JOIN dbo.Area a ON i.Area_ID = a.Area_ID
                        WHERE (@AcademicYearId IS NULL OR sr.Academic_Year_ID = @AcademicYearId)
                        GROUP BY a.G_id
                    ),
                    PoliceStats AS (
                        SELECT
                            a.G_id AS GovernorateId,
                            COUNT(*) AS TotalPoliceReports,
                            SUM(CASE WHEN pr.ReportStatus = 'Resolved' THEN 1 ELSE 0 END) AS ResolvedReports
                        FROM dbo.Police_Report pr
                        INNER JOIN dbo.Institution_service isrv ON pr.Ins_S_ID = isrv.Ins_S_ID
                        INNER JOIN dbo.Institution i ON isrv.Ins_ID = i.Ins_ID
                        INNER JOIN dbo.Area a ON i.Area_ID = a.Area_ID
                        WHERE (@StartDate IS NULL OR pr.ReportDate >= @StartDate)
                          AND (@EndDate IS NULL OR pr.ReportDate <= @EndDate)
                        GROUP BY a.G_id
                    ),
                    AmbStats AS (
                        SELECT
                            a.G_id AS GovernorateId,
                            COUNT(*) AS TotalAmbulanceIncidents,
                            SUM(CASE WHEN ai.IncidentStatus = 'Completed' THEN 1 ELSE 0 END) AS CompletedIncidents,
                            CAST(AVG(CASE WHEN ai.IncidentStatus = 'Completed' AND ai.ResponseTime_Minutes IS NOT NULL THEN ai.ResponseTime_Minutes END) AS DECIMAL(10,2)) AS AvgResponseMinutes
                        FROM dbo.Ambulance_Incident ai
                        INNER JOIN dbo.Institution_service isrv ON ai.Ins_S_ID = isrv.Ins_S_ID
                        INNER JOIN dbo.Institution i ON isrv.Ins_ID = i.Ins_ID
                        INNER JOIN dbo.Area a ON i.Area_ID = a.Area_ID
                        WHERE (@StartDate IS NULL OR ai.IncidentDate >= @StartDate)
                          AND (@EndDate IS NULL OR ai.IncidentDate <= @EndDate)
                        GROUP BY a.G_id
                    )
                    SELECT
                        g.G_id AS GovernorateId,
                        g.G_Name AS GovernorateName,
                        sp.PopulationYear,
                        sp.PopulationCount,
                        ISNULL(ic.TotalInstitutions, 0) AS TotalInstitutions,
                        ISNULL(ic.HospitalsCount, 0) AS HospitalsCount,
                        ISNULL(ic.SchoolsCount, 0) AS SchoolsCount,
                        ISNULL(ic.PoliceStationsCount, 0) AS PoliceStationsCount,
                        ISNULL(ic.AmbulanceCentersCount, 0) AS AmbulanceCentersCount,
                        ISNULL(ss.TotalSurgeries, 0) AS TotalSurgeries,
                        (ISNULL(ss.SuccessfulSurgeries, 0) + ISNULL(ss.UnsuccessfulSurgeries, 0)) AS ClassifiedSurgeries,
                        CAST(CASE WHEN (ISNULL(ss.SuccessfulSurgeries, 0) + ISNULL(ss.UnsuccessfulSurgeries, 0)) > 0
                            THEN ROUND(ss.SuccessfulSurgeries * 100.0 / (ss.SuccessfulSurgeries + ss.UnsuccessfulSurgeries), 2) END AS DECIMAL(5,2)) AS SurgicalSuccessRate,
                        ISNULL(es.TotalStudentResults, 0) AS TotalStudentResults,
                        CAST(CASE WHEN ISNULL(es.TotalStudentResults, 0) > 0
                            THEN ROUND(es.PassedStudents * 100.0 / es.TotalStudentResults, 2) END AS DECIMAL(5,2)) AS EducationPassRate,
                        ISNULL(ps.TotalPoliceReports, 0) AS TotalPoliceReports,
                        CAST(CASE WHEN ISNULL(ps.TotalPoliceReports, 0) > 0
                            THEN ROUND(ps.ResolvedReports * 100.0 / ps.TotalPoliceReports, 2) END AS DECIMAL(5,2)) AS PoliceResolutionRate,
                        ISNULL(ams.TotalAmbulanceIncidents, 0) AS TotalAmbulanceIncidents,
                        ISNULL(ams.CompletedIncidents, 0) AS CompletedIncidents,
                        ams.AvgResponseMinutes AS AvgAmbulanceResponseMinutes
                    FROM dbo.Governorate g
                    LEFT JOIN SelectedPop sp ON g.G_id = sp.GovernorateId
                    LEFT JOIN InstCounts ic ON g.G_id = ic.GovernorateId
                    LEFT JOIN SurgStats ss ON g.G_id = ss.GovernorateId
                    LEFT JOIN EduStats es ON g.G_id = es.GovernorateId
                    LEFT JOIN PoliceStats ps ON g.G_id = ps.GovernorateId
                    LEFT JOIN AmbStats ams ON g.G_id = ams.GovernorateId
                    ORDER BY g.G_Name;
                END;
                """);

            migrationBuilder.Sql("""
                CREATE OR ALTER PROCEDURE dbo.sp_GetTopStudents
                    @AcademicYearId INT = NULL,
                    @GovernorateId INT = NULL,
                    @InstitutionId INT = NULL,
                    @TopN INT = 10
                AS
                BEGIN
                    SET NOCOUNT ON;

                    SELECT TOP (@TopN)
                        DENSE_RANK() OVER (ORDER BY sr.Total_Score DESC, st.Student_Name ASC) AS RankPosition,
                        st.Student_ID AS StudentId,
                        st.Student_Code AS StudentCode,
                        st.Student_Name AS StudentName,
                        i.Ins_ID AS InstitutionId,
                        i.Ins_Name AS SchoolName,
                        g.G_id AS GovernorateId,
                        g.G_Name AS GovernorateName,
                        ay.A_Year_ID AS AcademicYearId,
                        ay.Year_Name AS YearName,
                        sr.Total_Score AS TotalScore,
                        sr.ResultStatus AS ResultStatus
                    FROM dbo.Student_Result sr
                    INNER JOIN dbo.Student st ON sr.Student_ID = st.Student_ID
                    INNER JOIN dbo.Academic_Year ay ON sr.Academic_Year_ID = ay.A_Year_ID
                    INNER JOIN dbo.Institution i ON st.Ins_ID = i.Ins_ID
                    INNER JOIN dbo.Area a ON i.Area_ID = a.Area_ID
                    INNER JOIN dbo.Governorate g ON a.G_id = g.G_id
                    WHERE (@AcademicYearId IS NULL OR sr.Academic_Year_ID = @AcademicYearId)
                      AND (@GovernorateId IS NULL OR g.G_id = @GovernorateId)
                      AND (@InstitutionId IS NULL OR i.Ins_ID = @InstitutionId)
                    ORDER BY sr.Total_Score DESC, st.Student_Name ASC;
                END;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.sp_GetTopStudents;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.sp_GetGovernorateComparison;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_GovernorateEqualitySummary;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_GovernorateLatestPopulation;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_InstitutionHierarchy;");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GovBalance.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class OptimizeDatabaseIndexesAndEngine : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Disable AUTO_CLOSE on SQL Server / LocalDB so database stays warm in RAM without 2-second cold reopen delays
            migrationBuilder.Sql("""
                DECLARE @dbName SYSNAME = DB_NAME();
                IF EXISTS (SELECT 1 FROM sys.databases WHERE name = @dbName AND is_auto_close_on = 1)
                BEGIN
                    DECLARE @sql NVARCHAR(MAX) = N'ALTER DATABASE ' + QUOTENAME(@dbName) + N' SET AUTO_CLOSE OFF WITH NO_WAIT;';
                    EXEC sp_executesql @sql;
                END
                """, suppressTransaction: true);

            // 2. Composite, Covering (INCLUDE), and Filtered Indexes for O(log N) Index-Only Analytics & Paginated Lists
            migrationBuilder.Sql("""
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Institution_Area_Type_Covering' AND object_id = OBJECT_ID('dbo.Institution'))
                CREATE NONCLUSTERED INDEX IX_Institution_Area_Type_Covering
                ON dbo.Institution (Area_ID, InstitutionTypeID)
                INCLUDE (Ins_Name, Address, Establishment_Date);

                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_InstitutionService_Inst_Covering' AND object_id = OBJECT_ID('dbo.Institution_service'))
                CREATE NONCLUSTERED INDEX IX_InstitutionService_Inst_Covering
                ON dbo.Institution_service (Ins_ID)
                INCLUDE (ServiceTypeID);

                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Surgery_Service_Date_Covering' AND object_id = OBJECT_ID('dbo.Surgery'))
                CREATE NONCLUSTERED INDEX IX_Surgery_Service_Date_Covering
                ON dbo.Surgery (Ins_S_ID, SurgeryDate DESC)
                INCLUDE (OutcomeID, SurgeryTypeID);

                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Surgery_Date_Covering' AND object_id = OBJECT_ID('dbo.Surgery'))
                CREATE NONCLUSTERED INDEX IX_Surgery_Date_Covering
                ON dbo.Surgery (SurgeryDate DESC)
                INCLUDE (Ins_S_ID, OutcomeID, SurgeryTypeID);

                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Ambulance_Completed_Filtered' AND object_id = OBJECT_ID('dbo.Ambulance_Incident'))
                CREATE NONCLUSTERED INDEX IX_Ambulance_Completed_Filtered
                ON dbo.Ambulance_Incident (Ins_S_ID, IncidentDate DESC)
                INCLUDE (ResponseTime_Minutes)
                WHERE IncidentStatus = 'Completed' AND ResponseTime_Minutes IS NOT NULL;

                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Ambulance_Date_Covering' AND object_id = OBJECT_ID('dbo.Ambulance_Incident'))
                CREATE NONCLUSTERED INDEX IX_Ambulance_Date_Covering
                ON dbo.Ambulance_Incident (IncidentDate DESC)
                INCLUDE (Ins_S_ID, IncidentStatus, IncidentType, ResponseTime_Minutes);

                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_PoliceReport_Service_Date_Covering' AND object_id = OBJECT_ID('dbo.Police_Report'))
                CREATE NONCLUSTERED INDEX IX_PoliceReport_Service_Date_Covering
                ON dbo.Police_Report (Ins_S_ID, ReportDate DESC)
                INCLUDE (ReportStatus, ReportCategory);

                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_PoliceReport_Date_Covering' AND object_id = OBJECT_ID('dbo.Police_Report'))
                CREATE NONCLUSTERED INDEX IX_PoliceReport_Date_Covering
                ON dbo.Police_Report (ReportDate DESC)
                INCLUDE (Ins_S_ID, ReportStatus, ReportCategory);

                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_StudentResult_Year_Score_Covering' AND object_id = OBJECT_ID('dbo.Student_Result'))
                CREATE NONCLUSTERED INDEX IX_StudentResult_Year_Score_Covering
                ON dbo.Student_Result (Academic_Year_ID, Total_Score DESC)
                INCLUDE (Student_ID, ResultStatus);

                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Student_Institution_Name_Covering' AND object_id = OBJECT_ID('dbo.Student'))
                CREATE NONCLUSTERED INDEX IX_Student_Institution_Name_Covering
                ON dbo.Student (Ins_ID, Student_Name)
                INCLUDE (Student_Code);

                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_StatRecord_Period_Metric_Covering' AND object_id = OBJECT_ID('dbo.Statistical_Record'))
                CREATE NONCLUSTERED INDEX IX_StatRecord_Period_Metric_Covering
                ON dbo.Statistical_Record (Period_id, Metric_ID)
                INCLUDE (Ins_S_ID, Metric_Value);

                EXEC sp_updatestats;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP INDEX IF EXISTS IX_StatRecord_Period_Metric_Covering ON dbo.Statistical_Record;
                DROP INDEX IF EXISTS IX_Student_Institution_Name_Covering ON dbo.Student;
                DROP INDEX IF EXISTS IX_StudentResult_Year_Score_Covering ON dbo.Student_Result;
                DROP INDEX IF EXISTS IX_PoliceReport_Date_Covering ON dbo.Police_Report;
                DROP INDEX IF EXISTS IX_PoliceReport_Service_Date_Covering ON dbo.Police_Report;
                DROP INDEX IF EXISTS IX_Ambulance_Date_Covering ON dbo.Ambulance_Incident;
                DROP INDEX IF EXISTS IX_Ambulance_Completed_Filtered ON dbo.Ambulance_Incident;
                DROP INDEX IF EXISTS IX_Surgery_Date_Covering ON dbo.Surgery;
                DROP INDEX IF EXISTS IX_Surgery_Service_Date_Covering ON dbo.Surgery;
                DROP INDEX IF EXISTS IX_InstitutionService_Inst_Covering ON dbo.Institution_service;
                DROP INDEX IF EXISTS IX_Institution_Area_Type_Covering ON dbo.Institution;
                """);
        }
    }
}

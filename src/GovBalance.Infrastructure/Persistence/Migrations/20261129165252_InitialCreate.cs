using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GovBalance.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.EnsureSchema(
                name: "infra");

            migrationBuilder.CreateTable(
                name: "Academic_Year",
                schema: "dbo",
                columns: table => new
                {
                    A_Year_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Year_Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Academic_Year", x => x.A_Year_ID);
                    table.CheckConstraint("CK_Academic_Year_Dates", "[EndDate] > [StartDate]");
                });

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                schema: "infra",
                columns: table => new
                {
                    AuditLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    UserEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    UserRole = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Action = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EntityName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EntityId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Summary = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    OldValuesJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NewValuesJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TimestampUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IpAddress = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.AuditLogId);
                });

            migrationBuilder.CreateTable(
                name: "Governorate",
                schema: "dbo",
                columns: table => new
                {
                    G_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    G_Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Governorate", x => x.G_id);
                });

            migrationBuilder.CreateTable(
                name: "Institution_Type",
                schema: "dbo",
                columns: table => new
                {
                    Ins_T_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ins_T_Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Institution_Type", x => x.Ins_T_ID);
                });

            migrationBuilder.CreateTable(
                name: "Performance_Metric",
                schema: "dbo",
                columns: table => new
                {
                    Metric_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Metric_Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Performance = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UnitOfMeasure = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Performance_Metric", x => x.Metric_ID);
                });

            migrationBuilder.CreateTable(
                name: "Reporting_Period",
                schema: "dbo",
                columns: table => new
                {
                    Period_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Period_Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Start_Date = table.Column<DateOnly>(type: "date", nullable: false),
                    End_Date = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reporting_Period", x => x.Period_ID);
                    table.CheckConstraint("CK_Reporting_Period_Dates", "[End_Date] >= [Start_Date]");
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                schema: "infra",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Service_Type",
                schema: "dbo",
                columns: table => new
                {
                    Service_Type_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Service_Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Service_Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Service_Type", x => x.Service_Type_ID);
                });

            migrationBuilder.CreateTable(
                name: "Surgery_Outcome",
                schema: "dbo",
                columns: table => new
                {
                    OutcomeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OutcomeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Surgery_Outcome", x => x.OutcomeID);
                });

            migrationBuilder.CreateTable(
                name: "Surgery_Type",
                schema: "dbo",
                columns: table => new
                {
                    SurgeryTypeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SurgeryTypeName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Surgery_Type", x => x.SurgeryTypeID);
                });

            migrationBuilder.CreateTable(
                name: "SystemSettings",
                schema: "infra",
                columns: table => new
                {
                    SettingKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SettingValueJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemSettings", x => x.SettingKey);
                });

            migrationBuilder.CreateTable(
                name: "Area",
                schema: "dbo",
                columns: table => new
                {
                    Area_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    A_Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    G_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Area", x => x.Area_ID);
                    table.ForeignKey(
                        name: "FK_Area_Governorate",
                        column: x => x.G_id,
                        principalSchema: "dbo",
                        principalTable: "Governorate",
                        principalColumn: "G_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Governorate_Population",
                schema: "dbo",
                columns: table => new
                {
                    G_id = table.Column<int>(type: "int", nullable: false),
                    Population_Year = table.Column<int>(type: "int", nullable: false),
                    Population_Count = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Governorate_Population", x => new { x.G_id, x.Population_Year });
                    table.CheckConstraint("CK_Governorate_Population_Count", "[Population_Count] >= 0");
                    table.CheckConstraint("CK_Governorate_Population_Year", "[Population_Year] BETWEEN 1900 AND 2100");
                    table.ForeignKey(
                        name: "FK_Governorate_Population_Governorate",
                        column: x => x.G_id,
                        principalSchema: "dbo",
                        principalTable: "Governorate",
                        principalColumn: "G_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RoleClaims",
                schema: "infra",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoleClaims_Roles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "infra",
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Institution",
                schema: "dbo",
                columns: table => new
                {
                    Ins_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ins_Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Establishment_Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Area_ID = table.Column<int>(type: "int", nullable: false),
                    InstitutionTypeID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Institution", x => x.Ins_ID);
                    table.ForeignKey(
                        name: "FK_Institution_Area",
                        column: x => x.Area_ID,
                        principalSchema: "dbo",
                        principalTable: "Area",
                        principalColumn: "Area_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Institution_InstitutionType",
                        column: x => x.InstitutionTypeID,
                        principalSchema: "dbo",
                        principalTable: "Institution_Type",
                        principalColumn: "Ins_T_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Institution_service",
                schema: "dbo",
                columns: table => new
                {
                    Ins_S_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ins_ID = table.Column<int>(type: "int", nullable: false),
                    ServiceTypeID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Institution_service", x => x.Ins_S_ID);
                    table.ForeignKey(
                        name: "FK_Institution_service_Institution",
                        column: x => x.Ins_ID,
                        principalSchema: "dbo",
                        principalTable: "Institution",
                        principalColumn: "Ins_ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Institution_service_ServiceType",
                        column: x => x.ServiceTypeID,
                        principalSchema: "dbo",
                        principalTable: "Service_Type",
                        principalColumn: "Service_Type_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Student",
                schema: "dbo",
                columns: table => new
                {
                    Student_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Student_Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Student_Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Ins_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Student", x => x.Student_ID);
                    table.ForeignKey(
                        name: "FK_Student_Institution",
                        column: x => x.Ins_ID,
                        principalSchema: "dbo",
                        principalTable: "Institution",
                        principalColumn: "Ins_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                schema: "infra",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    AssignedGovernorateId = table.Column<int>(type: "int", nullable: true),
                    AssignedInstitutionId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Infra_Users_Governorate",
                        column: x => x.AssignedGovernorateId,
                        principalSchema: "dbo",
                        principalTable: "Governorate",
                        principalColumn: "G_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Infra_Users_Institution",
                        column: x => x.AssignedInstitutionId,
                        principalSchema: "dbo",
                        principalTable: "Institution",
                        principalColumn: "Ins_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Ambulance_Incident",
                schema: "dbo",
                columns: table => new
                {
                    Incident_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IncidentDate = table.Column<DateOnly>(type: "date", nullable: false),
                    IncidentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ResponseTime_Minutes = table.Column<decimal>(type: "decimal(6,2)", nullable: true),
                    IncidentStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Ins_S_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ambulance_Incident", x => x.Incident_ID);
                    table.CheckConstraint("CK_Ambulance_Incident_ResponseTime", "[ResponseTime_Minutes] IS NULL OR [ResponseTime_Minutes] >= 0");
                    table.CheckConstraint("CK_Ambulance_Incident_Status", "[IncidentStatus] IN ('Completed', 'Cancelled', 'Unable to Respond')");
                    table.ForeignKey(
                        name: "FK_Ambulance_Incident_Institution_service",
                        column: x => x.Ins_S_ID,
                        principalSchema: "dbo",
                        principalTable: "Institution_service",
                        principalColumn: "Ins_S_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Police_Report",
                schema: "dbo",
                columns: table => new
                {
                    PoliceReport_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReportDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ReportCategory = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ReportStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Ins_S_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Police_Report", x => x.PoliceReport_ID);
                    table.CheckConstraint("CK_Police_Report_Status", "[ReportStatus] IN ('Resolved', 'Under Investigation', 'Unresolved')");
                    table.ForeignKey(
                        name: "FK_Police_Report_Institution_service",
                        column: x => x.Ins_S_ID,
                        principalSchema: "dbo",
                        principalTable: "Institution_service",
                        principalColumn: "Ins_S_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Statistical_Record",
                schema: "dbo",
                columns: table => new
                {
                    Record_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Metric_Value = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    Ins_S_ID = table.Column<int>(type: "int", nullable: false),
                    Metric_ID = table.Column<int>(type: "int", nullable: false),
                    Period_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Statistical_Record", x => x.Record_ID);
                    table.ForeignKey(
                        name: "FK_Statistical_Record_Institution_service",
                        column: x => x.Ins_S_ID,
                        principalSchema: "dbo",
                        principalTable: "Institution_service",
                        principalColumn: "Ins_S_ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Statistical_Record_Performance_Metric",
                        column: x => x.Metric_ID,
                        principalSchema: "dbo",
                        principalTable: "Performance_Metric",
                        principalColumn: "Metric_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Statistical_Record_Reporting_Period",
                        column: x => x.Period_id,
                        principalSchema: "dbo",
                        principalTable: "Reporting_Period",
                        principalColumn: "Period_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Surgery",
                schema: "dbo",
                columns: table => new
                {
                    SurgeryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SurgeryDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Ins_S_ID = table.Column<int>(type: "int", nullable: false),
                    SurgeryTypeID = table.Column<int>(type: "int", nullable: false),
                    OutcomeID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Surgery", x => x.SurgeryID);
                    table.ForeignKey(
                        name: "FK_Surgery_Institution_service",
                        column: x => x.Ins_S_ID,
                        principalSchema: "dbo",
                        principalTable: "Institution_service",
                        principalColumn: "Ins_S_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Surgery_Surgery_Outcome",
                        column: x => x.OutcomeID,
                        principalSchema: "dbo",
                        principalTable: "Surgery_Outcome",
                        principalColumn: "OutcomeID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Surgery_Surgery_Type",
                        column: x => x.SurgeryTypeID,
                        principalSchema: "dbo",
                        principalTable: "Surgery_Type",
                        principalColumn: "SurgeryTypeID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Student_Result",
                schema: "dbo",
                columns: table => new
                {
                    S_R_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Total_Score = table.Column<decimal>(type: "decimal(7,2)", nullable: false),
                    ResultStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Student_ID = table.Column<int>(type: "int", nullable: false),
                    Academic_Year_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Student_Result", x => x.S_R_ID);
                    table.CheckConstraint("CK_Student_Result_Score", "[Total_Score] >= 0");
                    table.CheckConstraint("CK_Student_Result_Status", "[ResultStatus] IN ('Pass', 'Fail')");
                    table.ForeignKey(
                        name: "FK_Student_Result_Academic_Year",
                        column: x => x.Academic_Year_ID,
                        principalSchema: "dbo",
                        principalTable: "Academic_Year",
                        principalColumn: "A_Year_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Student_Result_Student",
                        column: x => x.Student_ID,
                        principalSchema: "dbo",
                        principalTable: "Student",
                        principalColumn: "Student_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                schema: "infra",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Token = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    ExpiresAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RevokedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "infra",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserClaims",
                schema: "infra",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserClaims_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "infra",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserLogins",
                schema: "infra",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_UserLogins_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "infra",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                schema: "infra",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_UserRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "infra",
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRoles_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "infra",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserTokens",
                schema: "infra",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_UserTokens_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "infra",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "UQ_Academic_Year_Name",
                schema: "dbo",
                table: "Academic_Year",
                column: "Year_Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ambulance_Incident_IncidentDate",
                schema: "dbo",
                table: "Ambulance_Incident",
                column: "IncidentDate");

            migrationBuilder.CreateIndex(
                name: "IX_Ambulance_Incident_IncidentStatus",
                schema: "dbo",
                table: "Ambulance_Incident",
                column: "IncidentStatus");

            migrationBuilder.CreateIndex(
                name: "IX_Ambulance_Incident_Ins_S_ID",
                schema: "dbo",
                table: "Ambulance_Incident",
                column: "Ins_S_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Area_G_id",
                schema: "dbo",
                table: "Area",
                column: "G_id");

            migrationBuilder.CreateIndex(
                name: "UQ_Area_Governorate_Name",
                schema: "dbo",
                table: "Area",
                columns: new[] { "G_id", "A_Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_EntityName_EntityId",
                schema: "infra",
                table: "AuditLogs",
                columns: new[] { "EntityName", "EntityId" });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_TimestampUtc",
                schema: "infra",
                table: "AuditLogs",
                column: "TimestampUtc");

            migrationBuilder.CreateIndex(
                name: "UQ_Governorate_G_Name",
                schema: "dbo",
                table: "Governorate",
                column: "G_Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Institution_Area_ID",
                schema: "dbo",
                table: "Institution",
                column: "Area_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Institution_Ins_Name",
                schema: "dbo",
                table: "Institution",
                column: "Ins_Name");

            migrationBuilder.CreateIndex(
                name: "IX_Institution_InstitutionTypeID",
                schema: "dbo",
                table: "Institution",
                column: "InstitutionTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_Institution_service_ServiceTypeID",
                schema: "dbo",
                table: "Institution_service",
                column: "ServiceTypeID");

            migrationBuilder.CreateIndex(
                name: "UQ_Institution_service_Ins_Service",
                schema: "dbo",
                table: "Institution_service",
                columns: new[] { "Ins_ID", "ServiceTypeID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_Institution_Type_Ins_T_Name",
                schema: "dbo",
                table: "Institution_Type",
                column: "Ins_T_Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_Performance_Metric_Name",
                schema: "dbo",
                table: "Performance_Metric",
                column: "Metric_Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Police_Report_Ins_S_ID",
                schema: "dbo",
                table: "Police_Report",
                column: "Ins_S_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Police_Report_ReportDate",
                schema: "dbo",
                table: "Police_Report",
                column: "ReportDate");

            migrationBuilder.CreateIndex(
                name: "IX_Police_Report_ReportStatus",
                schema: "dbo",
                table: "Police_Report",
                column: "ReportStatus");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_Token",
                schema: "infra",
                table: "RefreshTokens",
                column: "Token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId",
                schema: "infra",
                table: "RefreshTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "UQ_Reporting_Period_Name",
                schema: "dbo",
                table: "Reporting_Period",
                column: "Period_Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RoleClaims_RoleId",
                schema: "infra",
                table: "RoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                schema: "infra",
                table: "Roles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UQ_Service_Type_Service_Name",
                schema: "dbo",
                table: "Service_Type",
                column: "Service_Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Statistical_Record_Metric_ID",
                schema: "dbo",
                table: "Statistical_Record",
                column: "Metric_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Statistical_Record_Period_id",
                schema: "dbo",
                table: "Statistical_Record",
                column: "Period_id");

            migrationBuilder.CreateIndex(
                name: "UQ_Statistical_Record_Service_Metric_Period",
                schema: "dbo",
                table: "Statistical_Record",
                columns: new[] { "Ins_S_ID", "Metric_ID", "Period_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_Student_Ins_Code",
                schema: "dbo",
                table: "Student",
                columns: new[] { "Ins_ID", "Student_Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Student_Result_Academic_Year_ID",
                schema: "dbo",
                table: "Student_Result",
                column: "Academic_Year_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Student_Result_ResultStatus",
                schema: "dbo",
                table: "Student_Result",
                column: "ResultStatus");

            migrationBuilder.CreateIndex(
                name: "UQ_Student_Result_Student_Year",
                schema: "dbo",
                table: "Student_Result",
                columns: new[] { "Student_ID", "Academic_Year_ID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Surgery_Ins_S_ID",
                schema: "dbo",
                table: "Surgery",
                column: "Ins_S_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Surgery_OutcomeID",
                schema: "dbo",
                table: "Surgery",
                column: "OutcomeID");

            migrationBuilder.CreateIndex(
                name: "IX_Surgery_SurgeryDate",
                schema: "dbo",
                table: "Surgery",
                column: "SurgeryDate");

            migrationBuilder.CreateIndex(
                name: "IX_Surgery_SurgeryTypeID",
                schema: "dbo",
                table: "Surgery",
                column: "SurgeryTypeID");

            migrationBuilder.CreateIndex(
                name: "UQ_Surgery_Outcome_Name",
                schema: "dbo",
                table: "Surgery_Outcome",
                column: "OutcomeName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_Surgery_Type_Name",
                schema: "dbo",
                table: "Surgery_Type",
                column: "SurgeryTypeName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserClaims_UserId",
                schema: "infra",
                table: "UserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLogins_UserId",
                schema: "infra",
                table: "UserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                schema: "infra",
                table: "UserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                schema: "infra",
                table: "Users",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_Users_AssignedGovernorateId",
                schema: "infra",
                table: "Users",
                column: "AssignedGovernorateId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_AssignedInstitutionId",
                schema: "infra",
                table: "Users",
                column: "AssignedInstitutionId");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                schema: "infra",
                table: "Users",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Ambulance_Incident",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "AuditLogs",
                schema: "infra");

            migrationBuilder.DropTable(
                name: "Governorate_Population",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Police_Report",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "RefreshTokens",
                schema: "infra");

            migrationBuilder.DropTable(
                name: "RoleClaims",
                schema: "infra");

            migrationBuilder.DropTable(
                name: "Statistical_Record",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Student_Result",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Surgery",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SystemSettings",
                schema: "infra");

            migrationBuilder.DropTable(
                name: "UserClaims",
                schema: "infra");

            migrationBuilder.DropTable(
                name: "UserLogins",
                schema: "infra");

            migrationBuilder.DropTable(
                name: "UserRoles",
                schema: "infra");

            migrationBuilder.DropTable(
                name: "UserTokens",
                schema: "infra");

            migrationBuilder.DropTable(
                name: "Performance_Metric",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Reporting_Period",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Academic_Year",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Student",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Institution_service",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Surgery_Outcome",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Surgery_Type",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Roles",
                schema: "infra");

            migrationBuilder.DropTable(
                name: "Users",
                schema: "infra");

            migrationBuilder.DropTable(
                name: "Service_Type",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Institution",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Area",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Institution_Type",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Governorate",
                schema: "dbo");
        }
    }
}

# GovBalance — Final Approved Database Schema Confirmation & Compatibility Report

This document confirms the approved 18-entity relational schema before Phase 2 implementation, reconciling [docs/GovBalance.sql](docs/GovBalance.sql), [docs/ERD_DatabaseI_Project_v2.svg](docs/ERD_DatabaseI_Project_v2.svg), [docs/ERD_Relational_Mapping.html](docs/ERD_Relational_Mapping.html), [docs/GovBalance_Normalization_Document.html](docs/GovBalance_Normalization_Document.html), and the approved project requirements.

---

## 1. Confirmation of Domain Entity Count & Integrity

- **Approved Domain Entities:** **Exactly 18** in the `dbo` schema. No entities were added, removed, merged, or renamed.
- **Approved Relationships:** **Exactly 17** foreign-key 1:M relationships preserved (including `Institution` ↔ `Service_Type` resolved through `Institution_service`).
- **Governorate Derivation Rule:** `Institution` links exclusively to `Area` (`Area_ID`); `Governorate` (`G_id`) is derived through `Area.G_id`. `Institution` has **no** direct `G_id` / `GovernorateId` column.
- **Framework Infrastructure Separation:** Authentication/RBAC (`infra.Users`, `infra.Roles`, `infra.UserRoles`, `infra.RefreshTokens`), audit logging (`infra.AuditLogs`), and application settings (`infra.SystemSettings` storing grading `MaxScore` & `PassingThreshold` configuration) live strictly in the `infra` schema as framework infrastructure and are **not** domain entities. No `GradingPolicies` domain entity is added.

---

## 2. Authoritative 18 Domain Entities (Physical SQL ↔ C# EF Core ↔ API Mapping)

| # | Physical SQL Table (`dbo`) | C# Domain Entity | Physical PK (`docs/GovBalance.sql`) | Physical Columns (`docs/GovBalance.sql`) | C# EF Core Properties | API DTO Exposure |
|---|---|---|---|---|---|---|
| 1 | `Governorate` | `Governorate` | `G_id` (`INT IDENTITY`) | `G_id`, `G_Name` | `GovernorateId`, `GovernorateName` | `governorateId`, `governorateName` |
| 2 | `Governorate_Population` | `GovernoratePopulation` | `G_id`, `Population_Year` *(Composite)* | `G_id` (FK), `Population_Year`, `Population_Count` | `GovernorateId`, `PopulationYear`, `PopulationCount` | `governorateId`, `populationYear`, `populationCount` |
| 3 | `Area` | `Area` | `Area_ID` (`INT IDENTITY`) | `Area_ID`, `A_Name`, `G_id` (FK) | `AreaId`, `AreaName`, `GovernorateId` | `areaId`, `areaName`, `governorateId` |
| 4 | `Institution_Type` | `InstitutionType` | `Ins_T_ID` (`INT IDENTITY`) | `Ins_T_ID`, `Ins_T_Name` | `InstitutionTypeId`, `TypeName` | `institutionTypeId`, `typeName` |
| 5 | `Institution` | `Institution` | `Ins_ID` (`INT IDENTITY`) | `Ins_ID`, `Ins_Name`, `Address`, `Establishment_Date`, `Area_ID` (FK), `InstitutionTypeID` (FK) | `InstitutionId`, `InstitutionName`, `Address`, `EstablishmentDate`, `AreaId`, `InstitutionTypeId` | `institutionId`, `institutionName`, `address`, `establishmentDate`, `areaId`, `institutionTypeId` |
| 6 | `Service_Type` | `ServiceType` | `Service_Type_ID` (`INT IDENTITY`) | `Service_Type_ID`, `Service_Name`, `Service_Category`, `Description` | `ServiceTypeId`, `ServiceName`, `ServiceCategory`, `Description` | `serviceTypeId`, `serviceName`, `serviceCategory`, `description` |
| 7 | `Institution_service` | `InstitutionService` | `Ins_S_ID` (`INT IDENTITY`) | `Ins_S_ID`, `Ins_ID` (FK), `ServiceTypeID` (FK) | `InstitutionServiceId`, `InstitutionId`, `ServiceTypeId` | `institutionServiceId`, `institutionId`, `serviceTypeId` |
| 8 | `Reporting_Period` | `ReportingPeriod` | `Period_ID` (`INT IDENTITY`) | `Period_ID`, `Period_Name`, `Start_Date`, `End_Date` | `PeriodId`, `PeriodName`, `StartDate`, `EndDate` | `periodId`, `periodName`, `startDate`, `endDate` |
| 9 | `Surgery_Type` | `SurgeryType` | `SurgeryTypeID` (`INT IDENTITY`) | `SurgeryTypeID`, `SurgeryTypeName` | `SurgeryTypeId`, `SurgeryTypeName` | `surgeryTypeId`, `surgeryTypeName` |
| 10 | `Surgery_Outcome` | `SurgeryOutcome` | `OutcomeID` (`INT IDENTITY`) | `OutcomeID`, `OutcomeName`, `Description` | `OutcomeId`, `OutcomeName`, `Description` | `outcomeId`, `outcomeName`, `description` |
| 11 | `Surgery` | `Surgery` | `SurgeryID` (`INT IDENTITY`) | `SurgeryID`, `SurgeryDate`, `Ins_S_ID` (FK), `SurgeryTypeID` (FK), `OutcomeID` (FK) | `SurgeryId`, `SurgeryDate`, `InstitutionServiceId`, `SurgeryTypeId`, `OutcomeId` | `surgeryId`, `surgeryDate`, `institutionServiceId`, `surgeryTypeId`, `outcomeId` |
| 12 | `Student` | `Student` | `Student_ID` (`INT IDENTITY`) | `Student_ID`, `Student_Code`, `Student_Name`, `Ins_ID` (FK) | `StudentId`, `StudentCode`, `StudentName`, `InstitutionId` | `studentId`, `studentCode`, `studentName`, `institutionId` |
| 13 | `Academic_Year` | `AcademicYear` | `A_Year_ID` (`INT IDENTITY`) | `A_Year_ID`, `Year_Name`, `StartDate`, `EndDate` | `AcademicYearId`, `YearName`, `StartDate`, `EndDate` | `academicYearId`, `yearName`, `startDate`, `endDate` |
| 14 | `Student_Result` | `StudentResult` | `S_R_ID` (`INT IDENTITY`) | `S_R_ID`, `Total_Score`, `ResultStatus`, `Student_ID` (FK), `Academic_Year_ID` (FK) | `StudentResultId`, `TotalScore`, `ResultStatus`, `StudentId`, `AcademicYearId` | `studentResultId`, `totalScore`, `resultStatus`, `studentId`, `academicYearId` |
| 15 | `Police_Report` | `PoliceReport` | `PoliceReport_ID` (`INT IDENTITY`) | `PoliceReport_ID`, `ReportDate`, `ReportCategory`, `ReportStatus`, `Ins_S_ID` (FK) | `PoliceReportId`, `ReportDate`, `ReportCategory`, `ReportStatus`, `InstitutionServiceId` | `policeReportId`, `reportDate`, `reportCategory`, `reportStatus`, `institutionServiceId` |
| 16 | `Ambulance_Incident` | `AmbulanceIncident` | `Incident_ID` (`INT IDENTITY`) | `Incident_ID`, `IncidentDate`, `IncidentType`, `ResponseTime_Minutes`, `IncidentStatus`, `Ins_S_ID` (FK) | `IncidentId`, `IncidentDate`, `IncidentType`, `ResponseTimeMinutes`, `IncidentStatus`, `InstitutionServiceId` | `incidentId`, `incidentDate`, `incidentType`, `responseTimeMinutes`, `incidentStatus`, `institutionServiceId` |
| 17 | `Performance_Metric` | `PerformanceMetric` | `Metric_ID` (`INT IDENTITY`) | `Metric_ID`, `Metric_Name`, `Performance`, `UnitOfMeasure` | `MetricId`, `MetricName`, `Description` *(mapped to column `Performance`)*, `UnitOfMeasure` | `metricId`, `metricName`, `description` *(mapped from DB `Performance`)*, `unitOfMeasure` |
| 18 | `Statistical_Record` | `StatisticalRecord` | `Record_ID` (`INT IDENTITY`) | `Record_ID`, `Metric_Value`, `Ins_S_ID` (FK), `Metric_ID` (FK), `Period_id` (FK) | `RecordId`, `MetricValue`, `InstitutionServiceId`, `MetricId`, `PeriodId` | `recordId`, `metricValue`, `institutionServiceId`, `metricId`, `periodId` |

> **API Mapping Note for `Performance_Metric.Performance`:** The physical SQL Server column stays `Performance` (`NVARCHAR(100) NULL`), mapped via EF Core `.HasColumnName("Performance")` to C# property `Description` and exposed consistently in API DTOs as `description` (documented in Swagger/API reference as backed by `Performance_Metric.Performance`).

---

## 3. All 17 Approved Foreign Key Relationships

1. `Area.G_id` → `Governorate.G_id` (`ON DELETE NO ACTION`)
2. `Governorate_Population.G_id` → `Governorate.G_id` (`ON DELETE CASCADE`)
3. `Institution.Area_ID` → `Area.Area_ID` (`ON DELETE NO ACTION`)
4. `Institution.InstitutionTypeID` → `Institution_Type.Ins_T_ID` (`ON DELETE NO ACTION`)
5. `Institution_service.Ins_ID` → `Institution.Ins_ID` (`ON DELETE CASCADE`)
6. `Institution_service.ServiceTypeID` → `Service_Type.Service_Type_ID` (`ON DELETE NO ACTION`)
7. `Student.Ins_ID` → `Institution.Ins_ID` (`ON DELETE CASCADE`)
8. `Student_Result.Student_ID` → `Student.Student_ID` (`ON DELETE CASCADE`)
9. `Student_Result.Academic_Year_ID` → `Academic_Year.A_Year_ID` (`ON DELETE NO ACTION`)
10. `Surgery.Ins_S_ID` → `Institution_service.Ins_S_ID` (`ON DELETE NO ACTION`)
11. `Surgery.SurgeryTypeID` → `Surgery_Type.SurgeryTypeID` (`ON DELETE NO ACTION`)
12. `Surgery.OutcomeID` → `Surgery_Outcome.OutcomeID` (`ON DELETE NO ACTION`)
13. `Police_Report.Ins_S_ID` → `Institution_service.Ins_S_ID` (`ON DELETE NO ACTION`)
14. `Ambulance_Incident.Ins_S_ID` → `Institution_service.Ins_S_ID` (`ON DELETE NO ACTION`)
15. `Statistical_Record.Ins_S_ID` → `Institution_service.Ins_S_ID` (`ON DELETE CASCADE`)
16. `Statistical_Record.Metric_ID` → `Performance_Metric.Metric_ID` (`ON DELETE NO ACTION`)
17. `Statistical_Record.Period_id` → `Reporting_Period.Period_ID` (`ON DELETE NO ACTION`)

---

## 4. Final Schema Comparison & Approved Deviations

| Area | `docs/GovBalance.sql` Baseline | Approved Implementation | Reason / Justification |
|---|---|---|---|
| **SQL Naming vs. C# Naming** | Physical `docs/` names (`G_id`, `Institution_service`, etc.) | Keep exact `docs/GovBalance.sql` physical table & column names; map via EF Core to clean PascalCase C# properties & API DTOs | Preserves 100% compatibility with academic ERD/Mapping/SQL while delivering clean C#/.NET conventions |
| **`Student.Student_Name` & `Reporting_Period.Period_Name`** | Present in `docs/` | Retained (`NVARCHAR(150) NOT NULL`, `NVARCHAR(100) NOT NULL`) | Omitted in Prompt §3 summary list but present in `docs/` single source of truth and needed by Modules E & H |
| **`Performance_Metric.Performance`** | Column named `Performance` | Physical column kept as `Performance`; mapped to C# `Description` and API `description` | Satisfies Prompt §3 (`Description`) while preserving physical `docs/` schema |
| **`Police_Report.ReportStatus`** | `IN ('Resolved', 'Under Investigation', 'Closed')` | `IN ('Resolved', 'Under Investigation', 'Unresolved')` | Approved Module F statuses; `'Closed'` removed |
| **`Ambulance_Incident.IncidentStatus` & `ResponseTime_Minutes`** | `IN ('Completed', 'Transferred', 'Cancelled')`, `ResponseTime_Minutes DECIMAL(5,2) NOT NULL` | `IN ('Completed', 'Cancelled', 'Unable to Respond')`, `ResponseTime_Minutes DECIMAL(6,2) NULL` (`>= 0` when non-null) | Approved Module G statuses; nullable response time prevents `Cancelled` / `Unable to Respond` rows from skewing averages |
| **`Student.Student_Code` uniqueness** | Global `UNIQUE (Student_Code)` | Per-institution `UNIQUE (Ins_ID, Student_Code)` | Matches Prompt §3 rule ("Prevent duplicate StudentCode values within the same institution") |
| **`Student_Result.Total_Score`** | `DECIMAL(5,2) CHECK (Total_Score BETWEEN 0 AND 100)` | `DECIMAL(7,2) CHECK (Total_Score >= 0)` | Supports configurable `MaxScore` & `PassingThreshold` stored in `infra.SystemSettings` / `appsettings.json` without adding a 19th domain entity |
| **SQL Server Engine Compatibility** | MySQL-style DDL (`TEXT`, `VARCHAR`, `ON DELETE RESTRICT`, manual PKs) | `NVARCHAR`, `IDENTITY(1,1)` on the 17 surrogate PKs, `ON DELETE NO ACTION` (and safe `CASCADE` rules avoiding SQL Server multiple-cascade-path errors) | Required for Microsoft SQL Server, EF Core Migrations, and full Arabic + English Unicode storage |
| **Additional Constraints & Indexes** | Base PK/FK/Unique constraints | Added `UNIQUE (G_id, A_Name)` on `Area`, `UNIQUE (Service_Name)` on `Service_Type`, `UNIQUE (Period_Name)` on `Reporting_Period`, `Population_Year BETWEEN 1900 AND 2100`, plus non-clustered FK/date/status indexes | Ensures data integrity and query performance for dashboards and comparisons |

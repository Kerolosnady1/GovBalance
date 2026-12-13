# GovBalance — Full-Stack Government Services & Equality Monitoring System

GovBalance is a centralized government services monitoring and statistical analysis platform designed to measure, monitor, and compare the availability, performance, and quality of public services across Egyptian governorates.

---

## 🏛️ System Architecture

### 1. Database Layer (Microsoft SQL Server)
- **Exact Approved Entities**: Strictly 18 project domain entities in the `dbo` schema conforming with `docs/GovBalance.sql`, ERD, and 4NF documentation:
  1. `Governorate`
  2. `Governorate_Population`
  3. `Area`
  4. `Institution_Type`
  5. `Institution` (governorate derived strictly through Area; no direct GovernorateID)
  6. `Service_Type`
  7. `Institution_service`
  8. `Surgery_Type`
  9. `Surgery_Outcome`
  10. `Surgery`
  11. `Student` (composite unique key on `(Ins_ID, Student_Code)`)
  12. `Academic_Year`
  13. `Student_Result`
  14. `Police_Report` (allowed statuses: `Resolved`, `Under Investigation`, `Unresolved`)
  15. `Ambulance_Incident` (allowed statuses: `Completed`, `Cancelled`, `Unable to Respond`; nullable `ResponseTime_Minutes`)
  16. `Reporting_Period`
  17. `Performance_Metric` (database column `Performance`, mapped to Description in API DTOs)
  18. `Statistical_Record`
- **Infrastructure Tables**: Identity, refresh tokens, audit logs, and settings stored in the isolated `infra` schema (e.g. `infra.Users`, `infra.Roles`, `infra.AuditLogs`, `infra.SystemSettings`).
- **SQL Views & Stored Procedures**:
  - `dbo.vw_InstitutionHierarchy`
  - `dbo.vw_GovernorateLatestPopulation`
  - `dbo.vw_GovernorateEqualitySummary`
  - `dbo.sp_GetGovernorateComparison`
  - `dbo.sp_GetTopStudents`

### 2. Backend Layer (ASP.NET Core .NET 10 LTS Web API)
- **C# / Clean Architecture**:
  - `GovBalance.Domain`: Pure domain entities, business policies (`InstitutionCompatibilityPolicy`), and custom domain exceptions.
  - `GovBalance.Application`: DTOs, query contracts, validation, interface definitions, and pure numerical calculators (`AnalyticsCalculator`).
  - `GovBalance.Infrastructure`: Entity Framework Core configurations, SQL Server persistence, Identity, JWT auth, QuestPDF & ClosedXML export services, and seeders.
  - `GovBalance.API`: RESTful controllers, Swagger documentation, JWT bearer middleware, and global exception handling.
- **RBAC Roles**:
  - `Super Admin`
  - `National Administrator`
  - `Governorate Administrator`
  - `Institution Manager`
  - `Data Entry Officer`
  - `Analyst / Viewer`

### 3. Frontend Layer (React 19 + TypeScript + Vite + Tailwind CSS)
- **Modern UI Stack**:
  - Lucide Icons & Recharts for interactive dashboards and density distributions.
  - Light & Dark theme toggle.
  - Full English (LTR) and Arabic (RTL) i18n support.
  - Interactive equality comparison engine with regional deficit alerts.
  - Real-time report exporting to PDF, Excel (.xlsx), and CSV.

---

## 🚀 Getting Started

### Prerequisites
- .NET 10 SDK
- Microsoft SQL Server 2022/2025
- Node.js v20+ & npm

### Database Setup & Migrations
1. Verify the connection string in `src/GovBalance.API/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=GovBalance;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True"
   }
   ```
2. Apply Entity Framework Core migrations to your SQL Server:
   ```powershell
   dotnet-ef database update --project src/GovBalance.Infrastructure --startup-project src/GovBalance.API
   ```

### Running the Backend API
```powershell
dotnet run --project src/GovBalance.API
```
The API starts on `http://localhost:5000` (or configured HTTPS port). Swagger UI is available at `/swagger`.

### Running the Frontend
```powershell
cd frontend
npm install
npm run dev
```
Open `http://localhost:5173` in your browser.

---

## 🔑 Demo Login Credentials

All demo accounts use the standard password: `Password123!`

| Role | Email | Scope |
| :--- | :--- | :--- |
| **Super Admin** | `superadmin@govbalance.gov.eg` | National / Unrestricted |
| **National Admin** | `nationaladmin@govbalance.gov.eg` | National / Unrestricted |
| **Governorate Admin** | `cairo.admin@govbalance.gov.eg` | Cairo Governorate |
| **Hospital Manager** | `hospital.manager@govbalance.gov.eg` | Al-Salam General Hospital |
| **Data Entry Officer** | `dataentry@govbalance.gov.eg` | Cairo Operations |
| **Policy Analyst** | `analyst@govbalance.gov.eg` | Read-only / Analytics |

---

## 🧪 Testing

Run all unit and integration tests:
```powershell
dotnet test tests/GovBalance.Tests/GovBalance.Tests.csproj -v minimal
```
Results: **14 passed, 0 failed**.

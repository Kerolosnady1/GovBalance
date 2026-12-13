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
- **Database Performance Indexes & Engine Tuning** (`20261213210000_OptimizeDatabaseIndexesAndEngine`):
  - `AUTO_CLOSE OFF` enforced on SQL Server / LocalDB to keep the buffer pool warm in RAM.
  - **11 Composite, Covering (`INCLUDE`), and Filtered Non-Clustered Indexes** across operational and directory tables (`Surgery`, `Ambulance_Incident`, `Police_Report`, `Student_Result`, `Student`, `Institution`, `Institution_service`, `Statistical_Record`) + `sp_updatestats`.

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
1. Verify the connection string in `src/GovBalance.API/appsettings.json` (configured out-of-the-box for SQL Server LocalDB):
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=GovBalance;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True"
   }
   ```
2. Migrations (`InitialCreate`, `AddViewsAndStoredProcedures`, and `OptimizeDatabaseIndexesAndEngine`) and real 27-governorate Egyptian seed data are applied **automatically on application startup** (`MigrateAsync()`). You can also run them manually via:
   ```powershell
   dotnet-ef database update --project src/GovBalance.Infrastructure --startup-project src/GovBalance.API
   ```

### Running the Full-Stack Website (Single Command — Offline & LAN Ready)
The production React frontend is pre-bundled into `src/GovBalance.API/wwwroot`, allowing both the web app and API to run together on a single port across `localhost` and local Wi-Fi / Hotspot:
```powershell
dotnet run --no-restore --project src/GovBalance.API --urls "http://*:5000"
```
- **Local Browser**: `http://localhost:5000`
- **Swagger UI**: `http://localhost:5000/swagger`
- **LAN / Mobile Hotspot**: `http://<YOUR-IPV4>:5000` (e.g., `http://192.168.137.1:5000`)

### Running the Frontend Dev Server (Optional for UI Development)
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

## ⚡ Database & Performance Optimization Update

A comprehensive database and query optimization pass was applied without altering the approved 18-entity `dbo` schema:

1. **SQL Server Engine & Indexing (`20261213210000_OptimizeDatabaseIndexesAndEngine`)**:
   - Disabled `AUTO_CLOSE` on SQL Server LocalDB (`SET AUTO_CLOSE OFF`) to eliminate 2+ second cold-reopen pauses after idle intervals.
   - Added **11 Composite Covering (`INCLUDE`) and Filtered Indexes** (including `WHERE IncidentStatus = 'Completed' AND ResponseTime_Minutes IS NOT NULL` on `Ambulance_Incident` and descending score/date indexes on `Student_Result`, `Surgery`, and `Police_Report`) for index-only scans (`Zero Key Lookups`), followed by `EXEC sp_updatestats`.
2. **EF Core Server-Side Aggregations & No-Tracking Projections**:
   - Replaced multi-level `.Include().ThenInclude()` entity-graph loading in `DashboardAndComparisonService` and operational services with lightweight server-side SQL `GROUP BY` aggregations and `.AsNoTracking()` scalar `.Select(...)` projections.
   - Added startup connection-pool warmup and fast-path seed verification in `GovBalanceDataSeeder`.
3. **HTTP & Frontend Bundle Optimization**:
   - Enabled **Brotli & Gzip Response Compression**, immutable static asset caching, dual-stack Kestrel binding (`http://*:5000`), and `React.lazy` route-level code splitting.

### 📊 Speed Comparison Benchmark (Before vs. After Optimization)

| Operation / Endpoint | Before Optimization | After Optimization | Speedup |
| :--- | :--- | :--- | :--- |
| **Initial Open / Login (After Idle)** | `~2,442 ms` | **`~270 ms`** | **~9x Faster** |
| **National Dashboard (27 Governorates × 4 Sectors)** | `363 ms` | **`27.5 ms`** | **~13.2x Faster** |
| **Healthcare Surgeries & Operational Tables** | `228 ms` | **`4.8 – 10.4 ms`** | **~22x Faster** |
| **Governorates & Institutions Directory** | `204 – 206 ms` | **`9.3 – 11.7 ms`** | **~18x Faster** |
| **Initial Frontend Payload Size** | `870 KB` (Uncompressed monolith) | **`118 KB`** (Code-split + Gzip/Brotli) | **~7.3x Lighter** |

---

## 🧪 Testing

Run all unit and integration tests:
```powershell
dotnet test tests/GovBalance.Tests/GovBalance.Tests.csproj -v minimal
```
Results: **14 passed, 0 failed**.

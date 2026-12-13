using GovBalance.Application.Common;
using GovBalance.Domain.Constants;
using GovBalance.Domain.Entities;
using GovBalance.Infrastructure.Identity;
using GovBalance.Infrastructure.Persistence;
using GovBalance.Infrastructure.Persistence.Infra;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace GovBalance.Infrastructure.Persistence.Seed;

public static class GovBalanceDataSeeder
{
    public static async Task SeedAsync(GovBalanceDbContext context, UserManager<AppUser> userManager, RoleManager<AppRole> roleManager)
    {
        // Fast-path: skip redundant role/user/seed checks when database is already fully seeded
        var alreadySeeded = await context.Governorates.AsNoTracking().CountAsync() == 27
                            && await context.Users.AsNoTracking().CountAsync() >= 6
                            && await context.SystemSettings.AsNoTracking().AnyAsync(s => s.SettingKey == "GradingConfiguration")
                            && !await context.Institutions.AsNoTracking().AnyAsync(i => i.InstitutionName.Contains("Al-Amal Specialized Hospital"));
        if (alreadySeeded)
        {
            return;
        }

        // 1. Seed Roles
        foreach (var roleName in SystemRoles.All)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new AppRole { Name = roleName });
            }
        }

        // 2. Seed Default Grading Configuration in SystemSettings if not present
        if (!await context.SystemSettings.AnyAsync(s => s.SettingKey == "GradingConfiguration"))
        {
            var defaultConfig = new GradingConfigurationDto
            {
                DefaultMaxScore = 100m,
                DefaultPassingThreshold = 50m
            };

            context.SystemSettings.Add(new SystemSetting
            {
                SettingKey = "GradingConfiguration",
                SettingValueJson = JsonSerializer.Serialize(defaultConfig),
                Description = "Default educational grading thresholds and policies",
                UpdatedAtUtc = DateTime.UtcNow,
                UpdatedBy = "SYSTEM"
            });
            await context.SaveChangesAsync();
        }

        // 3. Replace legacy 5-governorate fake seed with complete 27-governorate real Egypt dataset if needed
        var needsReseed = await context.Governorates.CountAsync() != 27
                          || await context.Institutions.AnyAsync(i => i.InstitutionName.Contains("Al-Amal Specialized Hospital"));

        if (needsReseed)
        {
            if (await context.Governorates.AnyAsync())
            {
                await ClearLegacyDomainDataAsync(context);
            }

            await SeedRealEgyptDataAsync(context);
        }

        // 4. Seed or update Standard Users for all 6 Roles
        var cairoId = await context.Governorates
            .Where(g => g.GovernorateName == "Cairo")
            .Select(g => (int?)g.GovernorateId)
            .FirstOrDefaultAsync() ?? 1;

        var kasrAlAinyId = await context.Institutions
            .Where(i => i.InstitutionName == "Kasr Al-Ainy University Hospital")
            .Select(i => (int?)i.InstitutionId)
            .FirstOrDefaultAsync() ?? 1;

        const string defaultPassword = "Password123!";

        var demoUsers = new (string Email, string Name, string Role, int? GovId, int? InstId)[]
        {
            ("superadmin@govbalance.gov.eg", "Super Administrator", SystemRoles.SuperAdmin, null, null),
            ("nationaladmin@govbalance.gov.eg", "Dr. Hany Shenouda", SystemRoles.NationalAdministrator, null, null),
            ("cairo.admin@govbalance.gov.eg", "Eng. Tarek Nour (Cairo Gov Admin)", SystemRoles.GovernorateAdministrator, cairoId, null),
            ("hospital.manager@govbalance.gov.eg", "Dr. Salma Raafat (Kasr Al-Ainy Mgr)", SystemRoles.InstitutionManager, cairoId, kasrAlAinyId),
            ("dataentry@govbalance.gov.eg", "Mostafa Kamel (Data Entry)", SystemRoles.DataEntryOfficer, cairoId, kasrAlAinyId),
            ("analyst@govbalance.gov.eg", "Rania Yassin (Policy Analyst)", SystemRoles.AnalystViewer, null, null)
        };

        foreach (var (email, name, role, govId, instId) in demoUsers)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new AppUser
                {
                    UserName = email,
                    Email = email,
                    FullName = name,
                    AssignedGovernorateId = govId,
                    AssignedInstitutionId = instId,
                    IsActive = true
                };

                var res = await userManager.CreateAsync(user, defaultPassword);
                if (res.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, role);
                }
            }
            else if (user.FullName != name || user.AssignedGovernorateId != govId || user.AssignedInstitutionId != instId)
            {
                user.FullName = name;
                user.AssignedGovernorateId = govId;
                user.AssignedInstitutionId = instId;
                await userManager.UpdateAsync(user);
            }
        }
    }

    private static async Task ClearLegacyDomainDataAsync(GovBalanceDbContext context)
    {
        if (context.Database.IsSqlServer())
        {
            await context.Database.ExecuteSqlRawAsync(@"
                UPDATE infra.Users SET AssignedGovernorateId = NULL, AssignedInstitutionId = NULL;

                DELETE FROM dbo.Statistical_Record;
                DELETE FROM dbo.Performance_Metric;
                DELETE FROM dbo.Reporting_Period;
                DELETE FROM dbo.Ambulance_Incident;
                DELETE FROM dbo.Police_Report;
                DELETE FROM dbo.Student_Result;
                DELETE FROM dbo.Academic_Year;
                DELETE FROM dbo.Student;
                DELETE FROM dbo.Surgery;
                DELETE FROM dbo.Surgery_Outcome;
                DELETE FROM dbo.Surgery_Type;
                DELETE FROM dbo.Institution_Service;
                DELETE FROM dbo.Service_Type;
                DELETE FROM dbo.Institution;
                DELETE FROM dbo.Institution_Type;
                DELETE FROM dbo.Area;
                DELETE FROM dbo.Governorate_Population;
                DELETE FROM dbo.Governorate;

                DBCC CHECKIDENT ('dbo.Statistical_Record', RESEED, 0);
                DBCC CHECKIDENT ('dbo.Performance_Metric', RESEED, 0);
                DBCC CHECKIDENT ('dbo.Reporting_Period', RESEED, 0);
                DBCC CHECKIDENT ('dbo.Ambulance_Incident', RESEED, 0);
                DBCC CHECKIDENT ('dbo.Police_Report', RESEED, 0);
                DBCC CHECKIDENT ('dbo.Student_Result', RESEED, 0);
                DBCC CHECKIDENT ('dbo.Academic_Year', RESEED, 0);
                DBCC CHECKIDENT ('dbo.Student', RESEED, 0);
                DBCC CHECKIDENT ('dbo.Surgery', RESEED, 0);
                DBCC CHECKIDENT ('dbo.Surgery_Outcome', RESEED, 0);
                DBCC CHECKIDENT ('dbo.Surgery_Type', RESEED, 0);
                DBCC CHECKIDENT ('dbo.Institution_Service', RESEED, 0);
                DBCC CHECKIDENT ('dbo.Service_Type', RESEED, 0);
                DBCC CHECKIDENT ('dbo.Institution', RESEED, 0);
                DBCC CHECKIDENT ('dbo.Institution_Type', RESEED, 0);
                DBCC CHECKIDENT ('dbo.Area', RESEED, 0);
                DBCC CHECKIDENT ('dbo.Governorate', RESEED, 0);
            ");
            context.ChangeTracker.Clear();
        }
        else
        {
            context.StatisticalRecords.RemoveRange(context.StatisticalRecords);
            context.PerformanceMetrics.RemoveRange(context.PerformanceMetrics);
            context.ReportingPeriods.RemoveRange(context.ReportingPeriods);
            context.AmbulanceIncidents.RemoveRange(context.AmbulanceIncidents);
            context.PoliceReports.RemoveRange(context.PoliceReports);
            context.StudentResults.RemoveRange(context.StudentResults);
            context.AcademicYears.RemoveRange(context.AcademicYears);
            context.Students.RemoveRange(context.Students);
            context.Surgeries.RemoveRange(context.Surgeries);
            context.SurgeryOutcomes.RemoveRange(context.SurgeryOutcomes);
            context.SurgeryTypes.RemoveRange(context.SurgeryTypes);
            context.InstitutionServices.RemoveRange(context.InstitutionServices);
            context.ServiceTypes.RemoveRange(context.ServiceTypes);
            context.Institutions.RemoveRange(context.Institutions);
            context.InstitutionTypes.RemoveRange(context.InstitutionTypes);
            context.Areas.RemoveRange(context.Areas);
            context.GovernoratePopulations.RemoveRange(context.GovernoratePopulations);
            context.Governorates.RemoveRange(context.Governorates);
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedRealEgyptDataAsync(GovBalanceDbContext context)
    {
        // Institution Types
        var instTypeNames = new[]
        {
            "General Hospital",
            "University Hospital",
            "Specialized Hospital",
            "Public Secondary School",
            "Central Police Station",
            "Emergency Ambulance Center"
        };

        var instTypeMap = new Dictionary<string, InstitutionType>(StringComparer.OrdinalIgnoreCase);
        foreach (var typeName in instTypeNames)
        {
            var entity = new InstitutionType { TypeName = typeName };
            context.InstitutionTypes.Add(entity);
            instTypeMap[typeName] = entity;
        }
        await context.SaveChangesAsync();

        // Service Types
        var surgeryService = new ServiceType { ServiceName = "General & Cardiac Surgery", ServiceCategory = "Healthcare", Description = "Inpatient surgical procedures and operating theater care" };
        var emergencyService = new ServiceType { ServiceName = "Accident & Emergency Care", ServiceCategory = "Healthcare", Description = "24/7 Emergency trauma and triage" };
        var secEducationService = new ServiceType { ServiceName = "Secondary General Education", ServiceCategory = "Education", Description = "Thanaweya Amma and STEM secondary curriculum" };
        var lawEnforceService = new ServiceType { ServiceName = "Public Crime & Patrol Dispatch", ServiceCategory = "Security", Description = "Citizen incident reporting and public safety dispatch" };
        var ambulanceService = new ServiceType { ServiceName = "Rapid Trauma Response Dispatch", ServiceCategory = "Ambulance", Description = "Egyptian Ambulance Organization (123) emergency dispatch" };

        context.ServiceTypes.AddRange(surgeryService, emergencyService, secEducationService, lawEnforceService, ambulanceService);
        await context.SaveChangesAsync();

        // Surgery Types & Outcomes
        var surgeryTypes = new[]
        {
            new SurgeryType { SurgeryTypeName = "Open Heart Bypass (CABG)" },
            new SurgeryType { SurgeryTypeName = "Laparoscopic Appendectomy" },
            new SurgeryType { SurgeryTypeName = "Total Knee Arthroplasty" },
            new SurgeryType { SurgeryTypeName = "Craniotomy Hematoma Evacuation" },
            new SurgeryType { SurgeryTypeName = "Cesarean Section" },
            new SurgeryType { SurgeryTypeName = "Cataract Phacoemulsification" }
        };
        context.SurgeryTypes.AddRange(surgeryTypes);

        var outcomeSuccess = new SurgeryOutcome { OutcomeName = "Successful", Description = "Patient discharged in stable condition without surgical complications" };
        var outcomeFailure = new SurgeryOutcome { OutcomeName = "Unsuccessful", Description = "Procedure failure or critical post-operative complications" };
        var outcomeFollowUp = new SurgeryOutcome { OutcomeName = "Under Follow-up", Description = "Active post-operative monitoring in ICU or ward" };
        context.SurgeryOutcomes.AddRange(outcomeSuccess, outcomeFailure, outcomeFollowUp);
        await context.SaveChangesAsync();

        // Academic Years
        var year2023 = new AcademicYear { YearName = "2023/2024", StartDate = new DateOnly(2023, 9, 15), EndDate = new DateOnly(2024, 6, 30) };
        var year2024 = new AcademicYear { YearName = "2024/2025", StartDate = new DateOnly(2024, 9, 15), EndDate = new DateOnly(2025, 6, 30) };
        context.AcademicYears.AddRange(year2023, year2024);
        await context.SaveChangesAsync();

        // Reporting Periods & Performance Metrics
        var periods = new[]
        {
            new ReportingPeriod { PeriodName = "2024-Q1", StartDate = new DateOnly(2024, 1, 1), EndDate = new DateOnly(2024, 3, 31) },
            new ReportingPeriod { PeriodName = "2024-Q2", StartDate = new DateOnly(2024, 4, 1), EndDate = new DateOnly(2024, 6, 30) },
            new ReportingPeriod { PeriodName = "2024-Q3", StartDate = new DateOnly(2024, 7, 1), EndDate = new DateOnly(2024, 9, 30) },
            new ReportingPeriod { PeriodName = "2024-Q4", StartDate = new DateOnly(2024, 10, 1), EndDate = new DateOnly(2024, 12, 31) },
            new ReportingPeriod { PeriodName = "2025-Q1", StartDate = new DateOnly(2025, 1, 1), EndDate = new DateOnly(2025, 3, 31) }
        };
        context.ReportingPeriods.AddRange(periods);

        var metricBedOccupancy = new PerformanceMetric { MetricName = "Bed Occupancy Rate", Description = "Percentage of inpatient beds occupied", UnitOfMeasure = "%" };
        var metricClassSize = new PerformanceMetric { MetricName = "Average Class Size", Description = "Average number of students per secondary classroom", UnitOfMeasure = "Students" };
        var metricCaseClearance = new PerformanceMetric { MetricName = "Case Clearance Rate", Description = "Percentage of filed reports resolved within quarter", UnitOfMeasure = "%" };
        context.PerformanceMetrics.AddRange(metricBedOccupancy, metricClassSize, metricCaseClearance);
        await context.SaveChangesAsync();

        // Seed all 27 Egyptian Governorates, Populations, Areas, Institutions & Services
        var rand = new Random(2025);
        var egyptianFirstNames = new[]
        {
            "Ahmed", "Mohamed", "Mahmoud", "Omar", "Youssef", "Mostafa", "Karim", "Khaled", "Tarek", "Amr",
            "Fatma", "Mariam", "Nourhan", "Salma", "Mona", "Aya", "Heba", "Yasmine", "Nada", "Dina"
        };
        var egyptianLastNames = new[]
        {
            "Hassan", "Ibrahim", "El-Sayed", "Farouk", "Abdelrahman", "Mansour", "Adel", "Nasser", "Shawky", "Soliman",
            "Mahfouz", "Radwan", "Gamal", "El-Masry", "Kamel", "Zaki", "Fawzy", "Metwally", "Tawfik", "Badr"
        };
        var policeCategories = new[] { "Traffic Violation", "Theft", "Public Disturbance", "Cybercrime & Fraud", "Property Dispute" };
        var ambulanceTypes = new[] { "Road Traffic Collision", "Cardiac Emergency", "Respiratory Distress", "Severe Trauma / Fall", "Obstetric Emergency" };

        var studentSeq = 10000;

        foreach (var spec in EgyptRealSeedData.Governorates)
        {
            var gov = new Governorate { GovernorateName = spec.Name };
            context.Governorates.Add(gov);
            await context.SaveChangesAsync();

            context.GovernoratePopulations.AddRange(
                new GovernoratePopulation { GovernorateId = gov.GovernorateId, PopulationYear = 2023, PopulationCount = spec.Pop2023 },
                new GovernoratePopulation { GovernorateId = gov.GovernorateId, PopulationYear = 2024, PopulationCount = spec.Pop2024 },
                new GovernoratePopulation { GovernorateId = gov.GovernorateId, PopulationYear = 2025, PopulationCount = spec.Pop2025 }
            );

            var areaMap = new Dictionary<string, Area>(StringComparer.OrdinalIgnoreCase);
            foreach (var areaName in spec.Areas)
            {
                var area = new Area { AreaName = areaName, GovernorateId = gov.GovernorateId };
                context.Areas.Add(area);
                areaMap[areaName] = area;
            }
            await context.SaveChangesAsync();

            foreach (var instSpec in spec.Institutions)
            {
                var inst = new Institution
                {
                    InstitutionName = instSpec.Name,
                    Address = instSpec.Address,
                    EstablishmentDate = new DateOnly(instSpec.EstYear, instSpec.EstMonth, instSpec.EstDay),
                    AreaId = areaMap[instSpec.AreaName].AreaId,
                    InstitutionTypeId = instTypeMap[instSpec.TypeName].InstitutionTypeId
                };
                context.Institutions.Add(inst);
                await context.SaveChangesAsync();

                if (instSpec.TypeName.Contains("Hospital", StringComparison.OrdinalIgnoreCase))
                {
                    var surgSvc = new InstitutionService { InstitutionId = inst.InstitutionId, ServiceTypeId = surgeryService.ServiceTypeId };
                    var emerSvc = new InstitutionService { InstitutionId = inst.InstitutionId, ServiceTypeId = emergencyService.ServiceTypeId };
                    context.InstitutionServices.AddRange(surgSvc, emerSvc);
                    await context.SaveChangesAsync();

                    var surgeryCount = spec.Pop2025 >= 5000000 ? 14 : 9;
                    for (int i = 0; i < surgeryCount; i++)
                    {
                        var roll = rand.NextDouble();
                        var outcome = roll < spec.SurgicalSuccessWeight
                            ? outcomeSuccess
                            : (roll < spec.SurgicalSuccessWeight + 0.06 ? outcomeFollowUp : outcomeFailure);

                        context.Surgeries.Add(new Surgery
                        {
                            InstitutionServiceId = surgSvc.InstitutionServiceId,
                            SurgeryTypeId = surgeryTypes[rand.Next(surgeryTypes.Length)].SurgeryTypeId,
                            OutcomeId = outcome.OutcomeId,
                            SurgeryDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-rand.Next(1, 360)))
                        });
                    }

                    foreach (var p in periods)
                    {
                        var occ = Math.Round((decimal)(68 + rand.NextDouble() * 26), 1);
                        context.StatisticalRecords.Add(new StatisticalRecord
                        {
                            InstitutionServiceId = surgSvc.InstitutionServiceId,
                            MetricId = metricBedOccupancy.MetricId,
                            PeriodId = p.PeriodId,
                            MetricValue = occ
                        });
                    }
                }
                else if (instSpec.TypeName.Contains("School", StringComparison.OrdinalIgnoreCase))
                {
                    var eduSvc = new InstitutionService { InstitutionId = inst.InstitutionId, ServiceTypeId = secEducationService.ServiceTypeId };
                    context.InstitutionServices.Add(eduSvc);
                    await context.SaveChangesAsync();

                    for (int s = 0; s < 4; s++)
                    {
                        studentSeq++;
                        var fullName = $"{egyptianFirstNames[rand.Next(egyptianFirstNames.Length)]} {egyptianLastNames[rand.Next(egyptianLastNames.Length)]}";
                        var student = new Student
                        {
                            StudentCode = $"EG-{gov.GovernorateId:D2}-{studentSeq}",
                            StudentName = fullName,
                            InstitutionId = inst.InstitutionId
                        };
                        context.Students.Add(student);
                        await context.SaveChangesAsync();

                        foreach (var yr in new[] { year2023, year2024 })
                        {
                            var passRoll = rand.NextDouble();
                            decimal score = passRoll < spec.EducationPassWeight
                                ? Math.Round((decimal)(52 + rand.NextDouble() * 46), 2)
                                : Math.Round((decimal)(28 + rand.NextDouble() * 21), 2);

                            context.StudentResults.Add(new StudentResult
                            {
                                StudentId = student.StudentId,
                                AcademicYearId = yr.AcademicYearId,
                                TotalScore = score,
                                ResultStatus = score >= 50m ? DomainStatuses.StudentResult.Pass : DomainStatuses.StudentResult.Fail
                            });
                        }
                    }

                    var avgClass = Math.Round((decimal)(spec.Pop2025 >= 5000000 ? 44 + rand.NextDouble() * 14 : 32 + rand.NextDouble() * 12), 1);
                    context.StatisticalRecords.Add(new StatisticalRecord
                    {
                        InstitutionServiceId = eduSvc.InstitutionServiceId,
                        MetricId = metricClassSize.MetricId,
                        PeriodId = periods[^1].PeriodId,
                        MetricValue = avgClass
                    });
                }
                else if (instSpec.TypeName.Contains("Police", StringComparison.OrdinalIgnoreCase))
                {
                    var polSvc = new InstitutionService { InstitutionId = inst.InstitutionId, ServiceTypeId = lawEnforceService.ServiceTypeId };
                    context.InstitutionServices.Add(polSvc);
                    await context.SaveChangesAsync();

                    var reportCount = spec.Pop2025 >= 5000000 ? 12 : 8;
                    for (int r = 0; r < reportCount; r++)
                    {
                        var roll = rand.NextDouble();
                        var status = roll < spec.PoliceResolveWeight
                            ? DomainStatuses.PoliceReport.Resolved
                            : (roll < spec.PoliceResolveWeight + 0.18
                                ? DomainStatuses.PoliceReport.UnderInvestigation
                                : DomainStatuses.PoliceReport.Unresolved);

                        context.PoliceReports.Add(new PoliceReport
                        {
                            InstitutionServiceId = polSvc.InstitutionServiceId,
                            ReportDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-rand.Next(1, 240))),
                            ReportCategory = policeCategories[rand.Next(policeCategories.Length)],
                            ReportStatus = status
                        });
                    }

                    context.StatisticalRecords.Add(new StatisticalRecord
                    {
                        InstitutionServiceId = polSvc.InstitutionServiceId,
                        MetricId = metricCaseClearance.MetricId,
                        PeriodId = periods[^1].PeriodId,
                        MetricValue = Math.Round((decimal)(spec.PoliceResolveWeight * 100), 1)
                    });
                }
                else if (instSpec.TypeName.Contains("Ambulance", StringComparison.OrdinalIgnoreCase))
                {
                    var ambSvc = new InstitutionService { InstitutionId = inst.InstitutionId, ServiceTypeId = ambulanceService.ServiceTypeId };
                    context.InstitutionServices.Add(ambSvc);
                    await context.SaveChangesAsync();

                    var incidentCount = spec.Pop2025 >= 5000000 ? 14 : 9;
                    for (int a = 0; a < incidentCount; a++)
                    {
                        var roll = rand.NextDouble();
                        string status;
                        decimal? respTime = null;

                        if (roll < 0.84)
                        {
                            status = DomainStatuses.AmbulanceIncident.Completed;
                            var jitter = (rand.NextDouble() - 0.5) * 6.0;
                            respTime = (decimal)Math.Round(Math.Max(4.0, spec.AvgAmbulanceMinutes + jitter), 1);
                        }
                        else if (roll < 0.94)
                        {
                            status = DomainStatuses.AmbulanceIncident.Cancelled;
                        }
                        else
                        {
                            status = DomainStatuses.AmbulanceIncident.UnableToRespond;
                        }

                        context.AmbulanceIncidents.Add(new AmbulanceIncident
                        {
                            InstitutionServiceId = ambSvc.InstitutionServiceId,
                            IncidentDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-rand.Next(1, 240))),
                            IncidentType = ambulanceTypes[rand.Next(ambulanceTypes.Length)],
                            ResponseTimeMinutes = respTime,
                            IncidentStatus = status
                        });
                    }
                }
            }

            await context.SaveChangesAsync();
        }
    }
}

using FluentValidation;
using GovBalance.Application.DTOs.Auth;
using GovBalance.Application.DTOs.Ambulance;
using GovBalance.Application.DTOs.Education;
using GovBalance.Application.DTOs.Geography;
using GovBalance.Application.DTOs.Healthcare;
using GovBalance.Application.DTOs.Institutions;
using GovBalance.Application.DTOs.Police;
using GovBalance.Application.DTOs.Statistics;
using GovBalance.Domain.Constants;

namespace GovBalance.Application.Validators;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8);
        RuleFor(x => x.Role).NotEmpty().Must(r => SystemRoles.All.Contains(r))
            .WithMessage("Invalid system role.");
    }
}

public class CreateGovernorateRequestValidator : AbstractValidator<CreateGovernorateRequest>
{
    public CreateGovernorateRequestValidator()
    {
        RuleFor(x => x.GovernorateName).NotEmpty().MaximumLength(100);
    }
}

public class UpsertGovernoratePopulationRequestValidator : AbstractValidator<UpsertGovernoratePopulationRequest>
{
    public UpsertGovernoratePopulationRequestValidator()
    {
        RuleFor(x => x.GovernorateId).GreaterThan(0);
        RuleFor(x => x.PopulationYear).InclusiveBetween(1900, 2100);
        RuleFor(x => x.PopulationCount).GreaterThanOrEqualTo(0);
    }
}

public class CreateAreaRequestValidator : AbstractValidator<CreateAreaRequest>
{
    public CreateAreaRequestValidator()
    {
        RuleFor(x => x.AreaName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.GovernorateId).GreaterThan(0);
    }
}

public class CreateInstitutionRequestValidator : AbstractValidator<CreateInstitutionRequest>
{
    public CreateInstitutionRequestValidator()
    {
        RuleFor(x => x.InstitutionName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Address).NotEmpty().MaximumLength(255);
        RuleFor(x => x.EstablishmentDate).LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)));
        RuleFor(x => x.AreaId).GreaterThan(0);
        RuleFor(x => x.InstitutionTypeId).GreaterThan(0);
    }
}

public class UpdateInstitutionRequestValidator : AbstractValidator<UpdateInstitutionRequest>
{
    public UpdateInstitutionRequestValidator()
    {
        RuleFor(x => x.InstitutionName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Address).NotEmpty().MaximumLength(255);
        RuleFor(x => x.EstablishmentDate).LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)));
        RuleFor(x => x.AreaId).GreaterThan(0);
        RuleFor(x => x.InstitutionTypeId).GreaterThan(0);
    }
}

public class CreateServiceTypeRequestValidator : AbstractValidator<CreateServiceTypeRequest>
{
    public CreateServiceTypeRequestValidator()
    {
        RuleFor(x => x.ServiceName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.ServiceCategory).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Description).MaximumLength(1000);
    }
}

public class CreateSurgeryRequestValidator : AbstractValidator<CreateSurgeryRequest>
{
    public CreateSurgeryRequestValidator()
    {
        RuleFor(x => x.SurgeryDate).LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)));
        RuleFor(x => x.InstitutionServiceId).GreaterThan(0);
        RuleFor(x => x.SurgeryTypeId).GreaterThan(0);
        RuleFor(x => x.OutcomeId).GreaterThan(0);
    }
}

public class CreateAcademicYearRequestValidator : AbstractValidator<CreateAcademicYearRequest>
{
    public CreateAcademicYearRequestValidator()
    {
        RuleFor(x => x.YearName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.EndDate).GreaterThan(x => x.StartDate)
            .WithMessage("EndDate must be strictly after StartDate.");
    }
}

public class CreateStudentRequestValidator : AbstractValidator<CreateStudentRequest>
{
    public CreateStudentRequestValidator()
    {
        RuleFor(x => x.StudentCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.StudentName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.InstitutionId).GreaterThan(0);
    }
}

public class CreateStudentResultRequestValidator : AbstractValidator<CreateStudentResultRequest>
{
    public CreateStudentResultRequestValidator()
    {
        RuleFor(x => x.StudentId).GreaterThan(0);
        RuleFor(x => x.AcademicYearId).GreaterThan(0);
        RuleFor(x => x.TotalScore).GreaterThanOrEqualTo(0);
    }
}

public class CreatePoliceReportRequestValidator : AbstractValidator<CreatePoliceReportRequest>
{
    public CreatePoliceReportRequestValidator()
    {
        RuleFor(x => x.ReportDate).LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)));
        RuleFor(x => x.ReportCategory).NotEmpty().MaximumLength(100);
        RuleFor(x => x.ReportStatus).NotEmpty()
            .Must(s => DomainStatuses.PoliceReport.Allowed.Contains(s))
            .WithMessage("ReportStatus must be Resolved, Under Investigation, or Unresolved.");
        RuleFor(x => x.InstitutionServiceId).GreaterThan(0);
    }
}

public class CreateAmbulanceIncidentRequestValidator : AbstractValidator<CreateAmbulanceIncidentRequest>
{
    public CreateAmbulanceIncidentRequestValidator()
    {
        RuleFor(x => x.IncidentDate).LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)));
        RuleFor(x => x.IncidentType).NotEmpty().MaximumLength(100);
        RuleFor(x => x.IncidentStatus).NotEmpty()
            .Must(s => DomainStatuses.AmbulanceIncident.Allowed.Contains(s))
            .WithMessage("IncidentStatus must be Completed, Cancelled, or Unable to Respond.");
        RuleFor(x => x.ResponseTimeMinutes)
            .GreaterThanOrEqualTo(0)
            .When(x => x.ResponseTimeMinutes.HasValue);
        RuleFor(x => x.ResponseTimeMinutes)
            .NotNull()
            .When(x => string.Equals(x.IncidentStatus, DomainStatuses.AmbulanceIncident.Completed, StringComparison.OrdinalIgnoreCase))
            .WithMessage("ResponseTimeMinutes is required when IncidentStatus is Completed.");
        RuleFor(x => x.InstitutionServiceId).GreaterThan(0);
    }
}

public class CreateReportingPeriodRequestValidator : AbstractValidator<CreateReportingPeriodRequest>
{
    public CreateReportingPeriodRequestValidator()
    {
        RuleFor(x => x.PeriodName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.EndDate).GreaterThanOrEqualTo(x => x.StartDate)
            .WithMessage("EndDate must be on or after StartDate.");
    }
}

public class CreatePerformanceMetricRequestValidator : AbstractValidator<CreatePerformanceMetricRequest>
{
    public CreatePerformanceMetricRequestValidator()
    {
        RuleFor(x => x.MetricName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Description).MaximumLength(100);
        RuleFor(x => x.UnitOfMeasure).NotEmpty().MaximumLength(50);
    }
}

public class CreateStatisticalRecordRequestValidator : AbstractValidator<CreateStatisticalRecordRequest>
{
    public CreateStatisticalRecordRequestValidator()
    {
        RuleFor(x => x.InstitutionServiceId).GreaterThan(0);
        RuleFor(x => x.MetricId).GreaterThan(0);
        RuleFor(x => x.PeriodId).GreaterThan(0);
    }
}

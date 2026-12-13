namespace GovBalance.Domain.Constants;

public static class SystemRoles
{
    public const string SuperAdmin = "Super Admin";
    public const string NationalAdministrator = "National Administrator";
    public const string GovernorateAdministrator = "Governorate Administrator";
    public const string InstitutionManager = "Institution Manager";
    public const string DataEntryOfficer = "Data Entry Officer";
    public const string AnalystViewer = "Analyst / Viewer";

    public static readonly IReadOnlyList<string> All =
    [
        SuperAdmin,
        NationalAdministrator,
        GovernorateAdministrator,
        InstitutionManager,
        DataEntryOfficer,
        AnalystViewer
    ];
}

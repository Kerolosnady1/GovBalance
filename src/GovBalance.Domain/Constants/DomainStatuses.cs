namespace GovBalance.Domain.Constants;

public static class DomainStatuses
{
    public static class PoliceReport
    {
        public const string Resolved = "Resolved";
        public const string UnderInvestigation = "Under Investigation";
        public const string Unresolved = "Unresolved";

        public static readonly IReadOnlySet<string> Allowed =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                Resolved,
                UnderInvestigation,
                Unresolved
            };
    }

    public static class AmbulanceIncident
    {
        public const string Completed = "Completed";
        public const string Cancelled = "Cancelled";
        public const string UnableToRespond = "Unable to Respond";

        public static readonly IReadOnlySet<string> Allowed =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                Completed,
                Cancelled,
                UnableToRespond
            };
    }

    public static class StudentResult
    {
        public const string Pass = "Pass";
        public const string Fail = "Fail";

        public static readonly IReadOnlySet<string> Allowed =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase) { Pass, Fail };
    }

    public static class SurgeryOutcome
    {
        public const string Successful = "Successful";
        public const string Unsuccessful = "Unsuccessful";

        public static bool IsClassified(string outcomeName) =>
            string.Equals(outcomeName, Successful, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(outcomeName, Unsuccessful, StringComparison.OrdinalIgnoreCase);
    }
}

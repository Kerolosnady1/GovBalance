namespace GovBalance.Domain.Policies;

public enum InstitutionSector
{
    Healthcare = 1,
    Education = 2,
    Police = 3,
    Ambulance = 4,
    Other = 5
}

public static class InstitutionCompatibilityPolicy
{
    public static InstitutionSector GetSector(string institutionTypeName)
    {
        if (string.IsNullOrWhiteSpace(institutionTypeName))
        {
            return InstitutionSector.Other;
        }

        var normalized = institutionTypeName.Trim().ToLowerInvariant();

        if (normalized.Contains("hospital") || normalized.Contains("clinic") || normalized.Contains("medical"))
        {
            return InstitutionSector.Healthcare;
        }

        if (normalized.Contains("school") || normalized.Contains("university") || normalized.Contains("academy") || normalized.Contains("college"))
        {
            return InstitutionSector.Education;
        }

        if (normalized.Contains("police") || normalized.Contains("security"))
        {
            return InstitutionSector.Police;
        }

        if (normalized.Contains("ambulance") || normalized.Contains("dispatch") || normalized.Contains("ems"))
        {
            return InstitutionSector.Ambulance;
        }

        return InstitutionSector.Other;
    }

    public static bool IsServiceCompatible(string institutionTypeName, string serviceCategory, string? serviceName = null)
    {
        var sector = GetSector(institutionTypeName);
        var cat = (serviceCategory ?? string.Empty).Trim().ToLowerInvariant();
        var name = (serviceName ?? string.Empty).Trim().ToLowerInvariant();

        return sector switch
        {
            InstitutionSector.Healthcare => cat is "health" or "healthcare" or "medical" or "surgery",
            InstitutionSector.Education => cat is "education" or "academic" or "higher education",
            InstitutionSector.Police => cat is "security" or "police" or "public safety"
                || (cat == "emergency" && (name.Contains("police") || name.Contains("patrol") || name.Contains("safety"))),
            InstitutionSector.Ambulance => cat is "ambulance" or "emergency medical" or "ems"
                || (cat == "emergency" && (name.Contains("ambulance") || name.Contains("ems") || name.Contains("trauma") || name.Contains("dispatch"))),
            InstitutionSector.Other => cat is "administrative" or "general" or "municipal" or "social" or "civil",
            _ => false
        };
    }

    public static bool IsHealthcareInstitution(string institutionTypeName) =>
        GetSector(institutionTypeName) == InstitutionSector.Healthcare;

    public static bool IsEducationalInstitution(string institutionTypeName) =>
        GetSector(institutionTypeName) == InstitutionSector.Education;

    public static bool IsPoliceInstitution(string institutionTypeName) =>
        GetSector(institutionTypeName) == InstitutionSector.Police;

    public static bool IsAmbulanceInstitution(string institutionTypeName) =>
        GetSector(institutionTypeName) == InstitutionSector.Ambulance;

    public static bool IsSurgicalService(string serviceName, string serviceCategory)
    {
        var cat = (serviceCategory ?? string.Empty).Trim().ToLowerInvariant();
        var name = (serviceName ?? string.Empty).Trim().ToLowerInvariant();
        return (cat is "health" or "healthcare" or "medical" or "surgery")
            && (name.Contains("surgery") || name.Contains("surgical"));
    }

    public static bool IsPoliceService(string serviceName, string serviceCategory)
    {
        var cat = (serviceCategory ?? string.Empty).Trim().ToLowerInvariant();
        var name = (serviceName ?? string.Empty).Trim().ToLowerInvariant();
        return cat is "security" or "police" or "public safety"
            || (cat == "emergency" && (name.Contains("police") || name.Contains("patrol") || name.Contains("safety")));
    }

    public static bool IsAmbulanceService(string serviceName, string serviceCategory)
    {
        var cat = (serviceCategory ?? string.Empty).Trim().ToLowerInvariant();
        var name = (serviceName ?? string.Empty).Trim().ToLowerInvariant();
        return cat is "ambulance" or "emergency medical" or "ems"
            || (cat == "emergency" && (name.Contains("ambulance") || name.Contains("ems") || name.Contains("trauma") || name.Contains("dispatch")));
    }
}

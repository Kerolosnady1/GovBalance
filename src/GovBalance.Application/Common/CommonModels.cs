namespace GovBalance.Application.Common;

public class PaginationQuery
{
    private const int MaxPageSize = 100;
    private int _pageNumber = 1;
    private int _pageSize = 20;

    public int PageNumber
    {
        get => _pageNumber;
        set => _pageNumber = value < 1 ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value < 1 ? 20 : Math.Min(value, MaxPageSize);
    }

    public string? Search { get; set; }
    public string? SortBy { get; set; }
    public string SortDirection { get; set; } = "asc";
}

public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; init; } = [];
    public int TotalCount { get; init; }
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasNextPage => PageNumber < TotalPages;
    public bool HasPreviousPage => PageNumber > 1;
}

public class GradingRuleConfig
{
    public decimal MaxScore { get; set; } = 100m;
    public decimal PassingThreshold { get; set; } = 50m;
}

public class GradingConfigurationDto
{
    public decimal DefaultMaxScore { get; set; } = 100m;
    public decimal DefaultPassingThreshold { get; set; } = 50m;
    public Dictionary<int, GradingRuleConfig> AcademicYearOverrides { get; set; } = new();
    public Dictionary<int, GradingRuleConfig> InstitutionTypeOverrides { get; set; } = new();
    public Dictionary<int, GradingRuleConfig> InstitutionOverrides { get; set; } = new();

    public GradingRuleConfig ResolveRule(int academicYearId, int institutionTypeId, int institutionId)
    {
        if (InstitutionOverrides.TryGetValue(institutionId, out var instRule))
        {
            return instRule;
        }

        if (AcademicYearOverrides.TryGetValue(academicYearId, out var yearRule))
        {
            return yearRule;
        }

        if (InstitutionTypeOverrides.TryGetValue(institutionTypeId, out var typeRule))
        {
            return typeRule;
        }

        return new GradingRuleConfig
        {
            MaxScore = DefaultMaxScore,
            PassingThreshold = DefaultPassingThreshold
        };
    }
}

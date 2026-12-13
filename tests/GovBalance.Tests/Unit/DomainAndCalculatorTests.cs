using GovBalance.Application.Common;
using GovBalance.Application.Services;
using GovBalance.Domain.Constants;
using GovBalance.Domain.Exceptions;
using GovBalance.Domain.Policies;
using Xunit;

namespace GovBalance.Tests.Unit;

public class DomainAndCalculatorTests
{
    [Fact]
    public void SafePercentage_CalculatesCorrectly_AndProtectsZeroDenominator()
    {
        Assert.Null(AnalyticsCalculator.SafePercentage(10, 0));
        Assert.Null(AnalyticsCalculator.SafePercentage(10, -5));
        Assert.Equal(50.00m, AnalyticsCalculator.SafePercentage(5, 10));
        Assert.Equal(33.33m, AnalyticsCalculator.SafePercentage(1, 3));
    }

    [Fact]
    public void Per100k_CalculatesCorrectly_AndProtectsZeroPopulation()
    {
        Assert.Null(AnalyticsCalculator.Per100k(5, null));
        Assert.Null(AnalyticsCalculator.Per100k(5, 0));
        Assert.Null(AnalyticsCalculator.Per100k(5, -100));

        // 10 institutions for 1,000,000 people = 1.00 per 100k
        Assert.Equal(1.00m, AnalyticsCalculator.Per100k(10, 1000000));
    }

    [Fact]
    public void ComputeSurgicalRates_ExcludesUnknownAndCalculatesProperly()
    {
        var (successRate, failureRate, classified) = AnalyticsCalculator.ComputeSurgicalRates(80, 20);

        Assert.Equal(100, classified);
        Assert.Equal(80.00m, successRate);
        Assert.Equal(20.00m, failureRate);

        // When 0 classified
        var (s0, f0, c0) = AnalyticsCalculator.ComputeSurgicalRates(0, 0);
        Assert.Equal(0, c0);
        Assert.Null(s0);
        Assert.Null(f0);
    }

    [Fact]
    public void ComputeAmbulanceResponseStats_ExcludesCancelledAndUnableToRespond()
    {
        var incidents = new List<(string Status, decimal? ResponseTime)>
        {
            (DomainStatuses.AmbulanceIncident.Completed, 10.0m),
            (DomainStatuses.AmbulanceIncident.Completed, 20.0m),
            (DomainStatuses.AmbulanceIncident.Cancelled, 5.0m),
            (DomainStatuses.AmbulanceIncident.Cancelled, null),
            (DomainStatuses.AmbulanceIncident.UnableToRespond, 15.0m),
            (DomainStatuses.AmbulanceIncident.Completed, null) // Completed but missing time
        };

        var (avg, min, max, count) = AnalyticsCalculator.ComputeAmbulanceResponseStats(incidents);

        Assert.Equal(2, count);
        Assert.Equal(15.00m, avg);
        Assert.Equal(10.0m, min);
        Assert.Equal(20.0m, max);
    }

    [Fact]
    public void EvaluateStudentResultStatus_AppliesThresholdCorrectly()
    {
        var rule = new GradingRuleConfig { MaxScore = 100m, PassingThreshold = 50m };

        Assert.Equal(DomainStatuses.StudentResult.Pass, AnalyticsCalculator.EvaluateStudentResultStatus(50m, rule));
        Assert.Equal(DomainStatuses.StudentResult.Pass, AnalyticsCalculator.EvaluateStudentResultStatus(75m, rule));
        Assert.Equal(DomainStatuses.StudentResult.Fail, AnalyticsCalculator.EvaluateStudentResultStatus(49.99m, rule));

        // Validation bounds
        Assert.Throws<DomainValidationException>(() => AnalyticsCalculator.EvaluateStudentResultStatus(-1m, rule));
        Assert.Throws<DomainValidationException>(() => AnalyticsCalculator.EvaluateStudentResultStatus(101m, rule));
    }

    [Theory]
    [InlineData("Public Hospital", "Healthcare", "Surgery", true)]
    [InlineData("General Hospital", "Security", "Patrol", false)]
    [InlineData("Public Secondary School", "Education", "Secondary Education", true)]
    [InlineData("Central Police Station", "Security", "Police Patrol", true)]
    [InlineData("Emergency Ambulance Center", "Ambulance", "Rapid Response", true)]
    [InlineData("Central Police Station", "Healthcare", "Surgery", false)]
    public void InstitutionCompatibilityPolicy_ValidatesExpectedPairings(string typeName, string category, string serviceName, bool expected)
    {
        var compatible = InstitutionCompatibilityPolicy.IsServiceCompatible(typeName, category, serviceName);
        Assert.Equal(expected, compatible);
    }
}

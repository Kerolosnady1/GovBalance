using GovBalance.Application.Common;
using GovBalance.Domain.Constants;
using GovBalance.Domain.Exceptions;

namespace GovBalance.Application.Services;

/// <summary>
/// Pure domain-accurate statistical and ratio calculators with explicit zero-denominator protection.
/// </summary>
public static class AnalyticsCalculator
{
    public static decimal? SafePercentage(int numerator, int denominator, int decimals = 2)
    {
        if (denominator <= 0)
        {
            return null;
        }

        return Math.Round(numerator * 100m / denominator, decimals, MidpointRounding.AwayFromZero);
    }

    public static decimal? Per100k(int count, int? populationCount, int decimals = 2)
    {
        if (!populationCount.HasValue || populationCount.Value <= 0)
        {
            return null;
        }

        return Math.Round(count * 100000m / populationCount.Value, decimals, MidpointRounding.AwayFromZero);
    }

    public static decimal? SafeRatio(int numerator, int denominator, int decimals = 2)
    {
        if (denominator <= 0)
        {
            return null;
        }

        return Math.Round((decimal)numerator / denominator, decimals, MidpointRounding.AwayFromZero);
    }

    public static (decimal? SuccessRate, decimal? FailureRate, int ClassifiedCount) ComputeSurgicalRates(
        int successfulCount,
        int unsuccessfulCount)
    {
        var classified = successfulCount + unsuccessfulCount;
        return (
            SafePercentage(successfulCount, classified),
            SafePercentage(unsuccessfulCount, classified),
            classified);
    }

    public static (decimal? Average, decimal? Min, decimal? Max, int ValidCount) ComputeAmbulanceResponseStats(
        IEnumerable<(string Status, decimal? ResponseTimeMinutes)> incidents)
    {
        var validTimes = incidents
            .Where(i => string.Equals(i.Status, DomainStatuses.AmbulanceIncident.Completed, StringComparison.OrdinalIgnoreCase)
                        && i.ResponseTimeMinutes.HasValue
                        && i.ResponseTimeMinutes.Value >= 0)
            .Select(i => i.ResponseTimeMinutes!.Value)
            .ToList();

        if (validTimes.Count == 0)
        {
            return (null, null, null, 0);
        }

        return (
            Math.Round(validTimes.Average(), 2, MidpointRounding.AwayFromZero),
            validTimes.Min(),
            validTimes.Max(),
            validTimes.Count);
    }

    public static string EvaluateStudentResultStatus(decimal totalScore, GradingRuleConfig rule)
    {
        if (rule.MaxScore <= 0)
        {
            throw new DomainValidationException("Configured MaxScore must be greater than zero.");
        }

        if (rule.PassingThreshold < 0 || rule.PassingThreshold > rule.MaxScore)
        {
            throw new DomainValidationException("Configured PassingThreshold must be between 0 and MaxScore.");
        }

        if (totalScore < 0 || totalScore > rule.MaxScore)
        {
            throw new DomainValidationException($"TotalScore ({totalScore}) must be between 0 and {rule.MaxScore}.");
        }

        return totalScore >= rule.PassingThreshold
            ? DomainStatuses.StudentResult.Pass
            : DomainStatuses.StudentResult.Fail;
    }
}

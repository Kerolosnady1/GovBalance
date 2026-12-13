using System.Text.Json;
using GovBalance.Application.Common;
using GovBalance.Application.Interfaces;
using GovBalance.Domain.Exceptions;
using GovBalance.Infrastructure.Persistence;
using GovBalance.Infrastructure.Persistence.Infra;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace GovBalance.Infrastructure.Services;

public class GradingConfigurationService(
    GovBalanceDbContext db,
    IConfiguration configuration,
    ICurrentUserService currentUser,
    IAuditService auditService) : IGradingConfigurationService
{
    public const string GradingSettingKey = "GradingConfiguration";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<GradingConfigurationDto> GetConfigurationAsync(CancellationToken cancellationToken = default)
    {
        var setting = await db.SystemSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.SettingKey == GradingSettingKey, cancellationToken);

        if (setting is not null)
        {
            var parsed = JsonSerializer.Deserialize<GradingConfigurationDto>(setting.SettingValueJson, JsonOptions);
            if (parsed is not null)
            {
                return parsed;
            }
        }

        return new GradingConfigurationDto
        {
            DefaultMaxScore = configuration.GetValue("Grading:DefaultMaxScore", 100m),
            DefaultPassingThreshold = configuration.GetValue("Grading:DefaultPassingThreshold", 50m)
        };
    }

    public async Task<GradingConfigurationDto> UpdateConfigurationAsync(
        GradingConfigurationDto input,
        CancellationToken cancellationToken = default)
    {
        ValidateRule("Default", input.DefaultMaxScore, input.DefaultPassingThreshold);
        foreach (var (key, rule) in input.AcademicYearOverrides)
        {
            ValidateRule($"AcademicYear:{key}", rule.MaxScore, rule.PassingThreshold);
        }

        foreach (var (key, rule) in input.InstitutionTypeOverrides)
        {
            ValidateRule($"InstitutionType:{key}", rule.MaxScore, rule.PassingThreshold);
        }

        foreach (var (key, rule) in input.InstitutionOverrides)
        {
            ValidateRule($"Institution:{key}", rule.MaxScore, rule.PassingThreshold);
        }

        var existing = await db.SystemSettings
            .FirstOrDefaultAsync(x => x.SettingKey == GradingSettingKey, cancellationToken);

        var oldConfig = existing is null
            ? null
            : JsonSerializer.Deserialize<GradingConfigurationDto>(existing.SettingValueJson, JsonOptions);

        var serialized = JsonSerializer.Serialize(input, JsonOptions);
        if (existing is null)
        {
            db.SystemSettings.Add(new SystemSetting
            {
                SettingKey = GradingSettingKey,
                SettingValueJson = serialized,
                Description = "Configurable grading scale (MaxScore and PassingThreshold) for Student_Result evaluation.",
                UpdatedAtUtc = DateTime.UtcNow,
                UpdatedBy = currentUser.Email ?? "system"
            });
        }
        else
        {
            existing.SettingValueJson = serialized;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = currentUser.Email ?? "system";
        }

        await db.SaveChangesAsync(cancellationToken);

        await auditService.LogAsync(
            existing is null ? "Create" : "Update",
            "SystemSettings",
            GradingSettingKey,
            $"Updated grading configuration (DefaultMaxScore={input.DefaultMaxScore}, DefaultPassingThreshold={input.DefaultPassingThreshold})",
            oldConfig,
            input,
            cancellationToken);

        return input;
    }

    private static void ValidateRule(string label, decimal maxScore, decimal passingThreshold)
    {
        if (maxScore <= 0)
        {
            throw new DomainValidationException($"{label} MaxScore must be greater than 0.");
        }

        if (passingThreshold < 0 || passingThreshold > maxScore)
        {
            throw new DomainValidationException($"{label} PassingThreshold must be between 0 and MaxScore ({maxScore}).");
        }
    }
}

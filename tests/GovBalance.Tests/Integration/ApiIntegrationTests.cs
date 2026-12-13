using System.Net;
using System.Net.Http.Json;
using GovBalance.Application.DTOs.Auth;
using GovBalance.Application.DTOs.Dashboard;
using GovBalance.Application.DTOs.Geography;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace GovBalance.Tests.Integration;

public class ApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Login_WithSuperAdmin_ReturnsValidToken()
    {
        var loginRequest = new LoginRequest("superadmin@govbalance.gov.eg", "Password123!");
        var response = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var authResult = await response.Content.ReadFromJsonAsync<AuthResponse>();

        Assert.NotNull(authResult);
        Assert.False(string.IsNullOrWhiteSpace(authResult.AccessToken));
        Assert.Equal("superadmin@govbalance.gov.eg", authResult.User.Email);
    }

    [Fact]
    public async Task GetNationalDashboard_WhenAuthorized_ReturnsRealData()
    {
        // 1. Authenticate
        var loginRequest = new LoginRequest("superadmin@govbalance.gov.eg", "Password123!");
        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);
        var authResult = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>();

        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", authResult!.AccessToken);

        // 2. Fetch National Dashboard
        var response = await _client.GetAsync("/api/dashboard/national");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var dashboard = await response.Content.ReadFromJsonAsync<NationalDashboardDto>();
        Assert.NotNull(dashboard);
        Assert.True(dashboard.TotalGovernorates >= 5);
        Assert.True(dashboard.TotalInstitutions >= 5);
        Assert.True(dashboard.TotalCoveredPopulation > 0);
    }

    [Fact]
    public async Task CompareGovernorates_ReturnsComparisonReport()
    {
        // 1. Authenticate
        var loginRequest = new LoginRequest("analyst@govbalance.gov.eg", "Password123!");
        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);
        var authResult = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>();

        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", authResult!.AccessToken);

        // 2. Compare Cairo (1) and Giza (2)
        var query = new GovernorateComparisonQuery
        {
            GovernorateIds = new List<int> { 1, 2 }
        };

        var response = await _client.PostAsJsonAsync("/api/comparisons/governorates", query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var report = await response.Content.ReadFromJsonAsync<GovernorateComparisonReportDto>();
        Assert.NotNull(report);
        Assert.Equal(2, report.Governorates.Count);
        Assert.NotEmpty(report.MetricDefinitions);
    }
}

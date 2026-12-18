using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using HighlightMCP.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HighlightMCP.ApiClient;

/// <summary>
/// Typed HTTP client for the CAST Highlight REST API (v5.x).
/// Base URL: {server}/Highlight/WS2/
/// Authentication: Bearer token (preferred) or Basic auth.
/// </summary>
public sealed class HighlightApiClient
{
    private readonly HttpClient _http;
    private readonly HighlightOptions _options;
    private readonly ILogger<HighlightApiClient> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    public HighlightApiClient(
        HttpClient http,
        IOptions<HighlightOptions> options,
        ILogger<HighlightApiClient> logger)
    {
        _http = http;
        _options = options.Value;
        _logger = logger;
        ConfigureClient();
    }

    // -----------------------------------------------------------------------
    // Client bootstrap
    // -----------------------------------------------------------------------

    private void ConfigureClient()
    {
        var baseUrl = _options.BaseUrl.TrimEnd('/') + '/';
        _http.BaseAddress = new Uri(baseUrl);
        _http.Timeout = TimeSpan.FromSeconds(
            _options.TimeoutSeconds > 0 ? _options.TimeoutSeconds : 30);

        _http.DefaultRequestHeaders.Accept.Clear();
        _http.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));

        // Auth: Bearer token takes priority over Basic
        if (!string.IsNullOrWhiteSpace(_options.BearerToken))
        {
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _options.BearerToken);
        }
        else if (!string.IsNullOrWhiteSpace(_options.Username))
        {
            var raw = $"{_options.Username}:{_options.Password ?? string.Empty}";
            var encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes(raw));
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", encoded);
        }
    }

    // -----------------------------------------------------------------------
    // Internal helpers
    // -----------------------------------------------------------------------

    private async Task<string> GetAsync(string path, CancellationToken ct)
    {
        _logger.LogDebug("GET {Path}", path);
        var response = await _http.GetAsync(path, ct);
        return await ReadResponseAsync(response, ct);
    }

    private async Task<string> PostAsync(string path, object? body, CancellationToken ct)
    {
        _logger.LogDebug("POST {Path}", path);
        var json = body != null ? JsonSerializer.Serialize(body, JsonOptions) : "{}";
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _http.PostAsync(path, content, ct);
        return await ReadResponseAsync(response, ct);
    }

    private static async Task<string> ReadResponseAsync(HttpResponseMessage response, CancellationToken ct)
    {
        var body = await response.Content.ReadAsStringAsync(ct);
        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Highlight API returned {(int)response.StatusCode} {response.ReasonPhrase}: {body}",
                null,
                response.StatusCode);
        }
        return body;
    }

    // -----------------------------------------------------------------------
    // Administration
    // -----------------------------------------------------------------------

    public Task<string> GetCompanyInfoAsync(int companyId, CancellationToken ct = default)
        => GetAsync($"companies/{companyId}", ct);

    public Task<string> GetCompanyAuditLogAsync(int companyId, CancellationToken ct = default)
        => GetAsync($"companies/{companyId}/audit", ct);

    // -----------------------------------------------------------------------
    // Applications
    // -----------------------------------------------------------------------

    public Task<string> GetApplicationsAsync(int domainId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/applications", ct);

    public Task<string> GetApplicationAsync(int domainId, int applicationId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/applications/{applicationId}", ct);

    public Task<string> GetApplicationAlertsAsync(int domainId, int applicationId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/applications/{applicationId}/alerts", ct);

    public Task<string> GetApplicationResultsAsync(int domainId, int applicationId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/applications/{applicationId}/results", ct);

    public Task<string> GetApplicationSnapshotAsync(int domainId, int applicationId, int resultId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/applications/{applicationId}/appResultSnapshot/{resultId}", ct);

    public Task<string> GetApplicationContainerizationAsync(int domainId, int applicationId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/applications/{applicationId}/containerization", ct);

    public Task<string> GetApplicationGoalTrackingAsync(int domainId, int applicationId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/applications/{applicationId}/goaltracking", ct);

    public Task<string> GetApplicationGoalTrackingTrendAsync(int domainId, int applicationId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/applications/{applicationId}/goaltracking/trend", ct);

    public Task<string> GetApplicationCloudRecommendationAsync(int domainId, int applicationId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/applications/{applicationId}/recommendation", ct);

    public Task<string> GetApplicationTechnicalDebtAsync(int domainId, int applicationId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/applications/{applicationId}/technicalDebt/aggregated", ct);

    public Task<string> GetApplicationThirdPartyAsync(int domainId, int applicationId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/applications/{applicationId}/thirdparty", ct);

    public Task<string> GetApplicationSegmentationsAsync(int domainId, int applicationId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/applications/{applicationId}/segmentations", ct);

    public Task<string> GetApplicationTagsAsync(int domainId, int applicationId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/applications/{applicationId}/tags", ct);

    public Task<string> GetApplicationTransferabilityAsync(int domainId, int applicationId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/applications/{applicationId}/transferability", ct);

    public Task<string> GetApplicationKeywordsAsync(int domainId, int applicationId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/applications/{applicationId}/keyword", ct);

    public Task<string> GetApplicationVulnerabilitiesAsync(int domainId, int applicationId, CancellationToken ct = default)
        => PostAsync($"domains/{domainId}/applications/vulnerabilities/aggregated",
            new { applicationIds = new[] { applicationId } }, ct);

    public Task<string> GetApplicationConversationAsync(int domainId, int applicationId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/applications/{applicationId}/conversation", ct);

    public Task<string> GetApplicationExportAsync(int domainId, int applicationId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/applications/{applicationId}/export", ct);

    // -----------------------------------------------------------------------
    // Domains
    // -----------------------------------------------------------------------

    public Task<string> GetDomainAsync(int domainId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}", ct);

    public Task<string> GetAllDomainsAsync(int domainId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/domains", ct);

    public Task<string> GetDomainCweRulesAsync(int domainId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/cwes/rules/aggregated", ct);

    // -----------------------------------------------------------------------
    // Alerts
    // -----------------------------------------------------------------------

    public Task<string> GetDomainAlertsAsync(int domainId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/alerts", ct);

    public Task<string> GetDomainAlertApplicationsAsync(int domainId, object filter, CancellationToken ct = default)
        => PostAsync($"domains/{domainId}/alerts/applications", filter, ct);

    // -----------------------------------------------------------------------
    // Cloud
    // -----------------------------------------------------------------------

    public Task<string> GetCloudDataAsync(int domainId, CancellationToken ct = default)
        => GetAsync($"cloud/data/{domainId}", ct);

    public Task<string> GetCloudContainerizationAsync(int domainId, CancellationToken ct = default)
        => GetAsync($"cloud/containerization/{domainId}", ct);

    public Task<string> GetCloudRequirementsAsync(int domainId, CancellationToken ct = default)
        => GetAsync($"cloud/requirements/{domainId}", ct);

    public Task<string> GetCloudPatternsAsync(CancellationToken ct = default)
        => GetAsync("cloud/pattern", ct);

    public Task<string> GetCloudTransferabilityAsync(int domainId, CancellationToken ct = default)
        => GetAsync($"cloud/transferability/{domainId}", ct);

    // -----------------------------------------------------------------------
    // Green
    // -----------------------------------------------------------------------

    public Task<string> GetGreenDataAsync(int domainId, CancellationToken ct = default)
        => GetAsync($"green/data/{domainId}", ct);

    public Task<string> GetGreenApplicationDataAsync(int domainId, int applicationId, CancellationToken ct = default)
        => GetAsync($"green/domains/{domainId}/applications/{applicationId}", ct);

    public Task<string> GetGreenRequirementsAsync(int domainId, CancellationToken ct = default)
        => GetAsync($"green/requirements/{domainId}", ct);

    public Task<string> GetGreenPatternsAsync(CancellationToken ct = default)
        => GetAsync("green/pattern", ct);

    // -----------------------------------------------------------------------
    // Components / Third-party
    // -----------------------------------------------------------------------

    public Task<string> GetThirdPartyComponentsAsync(int domainId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/thirdparty", ct);

    public Task<string> GetComponentCatalogAsync(int domainId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/componentCatalog", ct);

    public Task<string> GetDomainComponentsAsync(int domainId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/components", ct);

    public Task<string> GetComponentTimelineAsync(int domainId, int componentId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/components/{componentId}/timeline", ct);

    // -----------------------------------------------------------------------
    // Frameworks
    // -----------------------------------------------------------------------

    public Task<string> GetFrameworksAsync(int domainId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/framework", ct);

    public Task<string> GetFrameworkDescriptionsAsync(int domainId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/framework/description/aggregated", ct);

    // -----------------------------------------------------------------------
    // Goal Tracking
    // -----------------------------------------------------------------------

    public Task<string> GetGoalTrackingAsync(int domainId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/goaltracking", ct);

    public Task<string> GetGoalTrackingTrendAsync(int domainId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/goaltracking/trend", ct);

    public Task<string> GetGoalTrackingStatusAsync(int domainId, string indicator, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/goaltracking/status/{Uri.EscapeDataString(indicator)}", ct);

    public Task<string> GetAllGoalTrackingTypesAsync(CancellationToken ct = default)
        => GetAsync("goaltracking", ct);

    // -----------------------------------------------------------------------
    // Metrics
    // -----------------------------------------------------------------------

    public Task<string> GetCustomMetricsDefinitionAsync(int domainId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/metrics/custom", ct);

    public Task<string> GetCustomMetricsAggregatedAsync(int domainId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/metrics/custom/aggregated", ct);

    public Task<string> GetMetricsTopAsync(int domainId, object filter, CancellationToken ct = default)
        => PostAsync($"domains/{domainId}/metrics/top", filter, ct);

    public Task<string> GetQuestionsAsync(int domainId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/metrics/questions", ct);

    // -----------------------------------------------------------------------
    // Segmentations
    // -----------------------------------------------------------------------

    public Task<string> GetSegmentationsAsync(int domainId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/segmentations", ct);

    public Task<string> GetSegmentationApplicationsAsync(int domainId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/segmentations/applications", ct);

    public Task<string> GetSegmentationStatisticsAsync(int domainId, int segmentGroupId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/segmentations/{segmentGroupId}/statistics", ct);

    // -----------------------------------------------------------------------
    // Benchmark
    // -----------------------------------------------------------------------

    public Task<string> GetBenchmarkAsync(CancellationToken ct = default)
        => GetAsync("benchmark", ct);

    public Task<string> GetBenchmarkAlertsAsync(CancellationToken ct = default)
        => GetAsync("benchmark/alerts", ct);

    // -----------------------------------------------------------------------
    // AI Strategy
    // -----------------------------------------------------------------------

    public Task<string> GetAiOpportunitiesAsync(int domainId, CancellationToken ct = default)
        => GetAsync($"aiStrategy/opportunity/domains/{domainId}", ct);

    public Task<string> GetAiOpportunitiesByApplicationAsync(int domainId, int applicationId, CancellationToken ct = default)
        => GetAsync($"aiStrategy/opportunity/domains/{domainId}/applications/{applicationId}", ct);

    public Task<string> GetAiPatternsAsync(CancellationToken ct = default)
        => GetAsync("aiStrategy/pattern", ct);

    // -----------------------------------------------------------------------
    // Licenses
    // -----------------------------------------------------------------------

    public Task<string> GetLicensesAsync(int domainId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/licenses", ct);

    public Task<string> GetLicenseProfilesAsync(int domainId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/licenses/profiles", ct);

    // -----------------------------------------------------------------------
    // Tags
    // -----------------------------------------------------------------------

    public Task<string> GetTagsAsync(int domainId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/tags", ct);

    // -----------------------------------------------------------------------
    // Health
    // -----------------------------------------------------------------------

    public Task<string> GetHealthPatternsAsync(CancellationToken ct = default)
        => GetAsync("health/pattern", ct);

    // -----------------------------------------------------------------------
    // Dependencies
    // -----------------------------------------------------------------------

    public Task<string> GetDependenciesByApplicationAsync(int applicationId, CancellationToken ct = default)
        => GetAsync($"resources/application/{applicationId}/dependencies", ct);

    // -----------------------------------------------------------------------
    // Surveys / Campaigns
    // -----------------------------------------------------------------------

    public Task<string> GetCampaignsAsync(int domainId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/campaigns", ct);

    public Task<string> GetCampaignAsync(int domainId, int campaignId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/campaigns/{campaignId}", ct);

    // -----------------------------------------------------------------------
    // Object Links
    // -----------------------------------------------------------------------

    public Task<string> GetLinksByDomainAsync(int domainId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/links", ct);

    public Task<string> GetLinksByApplicationAsync(int domainId, int applicationId, CancellationToken ct = default)
        => GetAsync($"domains/{domainId}/links/applications/{applicationId}", ct);
}

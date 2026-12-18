using System.ComponentModel;
using System.Text.Json;
using HighlightMCP.ApiClient;
using HighlightMCP.Configuration;
using Microsoft.Extensions.Options;
using ModelContextProtocol.Server;

namespace HighlightMCP.Tools;

/// <summary>
/// MCP tools for portfolio metrics, custom indicators, and benchmark data.
/// </summary>
[McpServerToolType]
public sealed class MetricsTools(
    HighlightApiClient client,
    IOptions<HighlightOptions> options)
{
    private readonly HighlightOptions _cfg = options.Value;

    private int ResolveDomainId(int? domainId) =>
        domainId ?? (_cfg.DefaultDomainId > 0
            ? _cfg.DefaultDomainId
            : throw new InvalidOperationException(
                "No domainId provided and DefaultDomainId is not configured in appsettings.json."));

    // -----------------------------------------------------------------------

    [McpServerTool]
    [Description(
        "Get industry benchmark metrics from Highlight's global benchmark database. " +
        "Returns average scores for Software Health, Cloud Readiness, Open-Source Risk, " +
        "and other metrics segmented by industry, technology, and application size. " +
        "Use this to contextualize your portfolio scores against the market.")]
    public async Task<string> GetBenchmark(CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetBenchmarkAsync(cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get benchmark alert thresholds: the industry benchmark values used to determine " +
        "when a metric is considered below average, average, or above average.")]
    public async Task<string> GetBenchmarkAlerts(CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetBenchmarkAlertsAsync(cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get custom indicator definitions for a domain. " +
        "Custom indicators are user-defined metrics calculated from combinations " +
        "of standard Highlight metrics using configurable formulas.")]
    public async Task<string> GetCustomMetricsDefinition(
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetCustomMetricsDefinitionAsync(ResolveDomainId(domainId), cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get aggregated values for all custom indicators in a domain. " +
        "Returns the computed value of each custom indicator across the application portfolio.")]
    public async Task<string> GetCustomMetricsAggregated(
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetCustomMetricsAggregatedAsync(ResolveDomainId(domainId), cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get the top N applications ranked by a specific metric. " +
        "Useful for identifying the best and worst performers for any Highlight indicator. " +
        "The metric parameter should be a valid Highlight metric key " +
        "(e.g., 'softwareHealth', 'cloudReady', 'openSourceSafety', 'greenIndex').")]
    public async Task<string> GetMetricsTop(
        [Description(
            "The metric key to rank by. Examples: 'softwareHealth', 'cloudReady', " +
            "'openSourceSafety', 'greenIndex', 'transferability'.")] string metric,
        [Description("Number of top results to return (default: 10).")] int top = 10,
        [Description("If true, returns lowest-scoring applications (worst performers).")] bool ascending = false,
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var filter = new
            {
                metric,
                top,
                ascending
            };
            return await client.GetMetricsTopAsync(ResolveDomainId(domainId), filter, cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get survey question definitions for a domain. " +
        "Highlight surveys allow collecting qualitative data about applications " +
        "to complement automated analysis. Returns all configured survey questions.")]
    public async Task<string> GetSurveyQuestions(
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetQuestionsAsync(ResolveDomainId(domainId), cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    // -----------------------------------------------------------------------

    private static string Error(Exception ex) =>
        JsonSerializer.Serialize(new
        {
            error = true,
            message = ex.Message,
            type = ex.GetType().Name
        });
}

using System.ComponentModel;
using System.Text.Json;
using HighlightMCP.ApiClient;
using HighlightMCP.Configuration;
using Microsoft.Extensions.Options;
using ModelContextProtocol.Server;

namespace HighlightMCP.Tools;

/// <summary>
/// MCP tools for querying Highlight domains, goal tracking, alerts, and portfolio-wide data.
/// </summary>
[McpServerToolType]
public sealed class DomainTools(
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
        "Get information about a specific Highlight domain (portfolio). " +
        "Returns the domain name, description, parent domain, and configuration details. " +
        "A domain groups a set of applications in the Highlight portfolio.")]
    public async Task<string> GetDomain(
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetDomainAsync(ResolveDomainId(domainId), cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get all child domains (sub-portfolios) under a given parent domain. " +
        "Useful for navigating the domain hierarchy in large organizations.")]
    public async Task<string> GetAllDomains(
        [Description("Parent Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetAllDomainsAsync(ResolveDomainId(domainId), cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get the top 20 alerts for a domain: applications with the most critical risks, " +
        "sorted by severity. Each alert includes the health factor violated, " +
        "its value, and the affected application.")]
    public async Task<string> GetDomainAlerts(
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetDomainAlertsAsync(ResolveDomainId(domainId), cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get current goal tracking for a domain: all configured quality/health/security goals, " +
        "their current values, target thresholds, and achievement status.")]
    public async Task<string> GetGoalTracking(
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetGoalTrackingAsync(ResolveDomainId(domainId), cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get goal tracking trend over time for a domain. " +
        "Returns historical data showing how key metrics have evolved across analysis cycles.")]
    public async Task<string> GetGoalTrackingTrend(
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetGoalTrackingTrendAsync(ResolveDomainId(domainId), cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get the current value of a specific tracking indicator for a domain. " +
        "Use this to check a precise metric (e.g., 'softwareHealth', 'cloudReady', 'greenIndex').")]
    public async Task<string> GetGoalTrackingStatus(
        [Description("The indicator name/key to check (e.g., 'softwareHealth', 'cloudReady', 'openSourceRisk').")] string indicator,
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetGoalTrackingStatusAsync(ResolveDomainId(domainId), indicator, cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get all available goal tracking types (indicator definitions) in Highlight. " +
        "Returns the full list of trackable indicators and their metadata.")]
    public async Task<string> GetAllGoalTrackingTypes(CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetAllGoalTrackingTypesAsync(cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get all segmentation group definitions for a domain. " +
        "Segmentations allow grouping applications into segments based on metric thresholds " +
        "(e.g., 'Red/Yellow/Green' portfolios).")]
    public async Task<string> GetSegmentations(
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetSegmentationsAsync(ResolveDomainId(domainId), cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get segmentation assignment for all applications in a domain. " +
        "Shows which segment each application falls into across all segmentation groups.")]
    public async Task<string> GetSegmentationApplications(
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetSegmentationApplicationsAsync(ResolveDomainId(domainId), cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get statistics for a specific segmentation group in a domain: " +
        "how many applications are in each segment and aggregate metric values per segment.")]
    public async Task<string> GetSegmentationStatistics(
        [Description("The segmentation group ID.")] int segmentGroupId,
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetSegmentationStatisticsAsync(ResolveDomainId(domainId), segmentGroupId, cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get CWE (Common Weakness Enumeration) code weakness rules aggregated for a domain. " +
        "Returns the count of violations per CWE category across all applications.")]
    public async Task<string> GetDomainCweRules(
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetDomainCweRulesAsync(ResolveDomainId(domainId), cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get all tags defined in a domain. Tags are used to categorize and filter applications " +
        "in the Highlight portfolio view.")]
    public async Task<string> GetDomainTags(
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetTagsAsync(ResolveDomainId(domainId), cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get company administration information including name, industry, and configuration. " +
        "Requires the companyId from configuration.")]
    public async Task<string> GetCompanyInfo(
        [Description("Highlight company ID. If not provided, uses CompanyId from configuration.")] int? companyId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var id = companyId ?? (_cfg.CompanyId > 0
                ? _cfg.CompanyId
                : throw new InvalidOperationException("No companyId provided and CompanyId is not configured."));
            return await client.GetCompanyInfoAsync(id, cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get all active campaigns for a domain. " +
        "Campaigns are used to track analysis waves and survey responses across the portfolio.")]
    public async Task<string> GetCampaigns(
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetCampaignsAsync(ResolveDomainId(domainId), cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get all object links for a domain, showing logical relationships between applications " +
        "(e.g., dependencies, integrations, call flows).")]
    public async Task<string> GetDomainLinks(
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetLinksByDomainAsync(ResolveDomainId(domainId), cancellationToken);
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

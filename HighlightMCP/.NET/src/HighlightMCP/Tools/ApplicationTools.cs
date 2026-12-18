using System.ComponentModel;
using System.Text.Json;
using HighlightMCP.ApiClient;
using HighlightMCP.Configuration;
using Microsoft.Extensions.Options;
using ModelContextProtocol.Server;

namespace HighlightMCP.Tools;

/// <summary>
/// MCP tools for managing and querying Highlight applications.
/// </summary>
[McpServerToolType]
public sealed class ApplicationTools(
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
        "List all applications registered in a Highlight domain. " +
        "Returns a JSON array with each application's id, name, technologies, " +
        "last analysis date, and aggregated scores (Software Health, Cloud Readiness, etc.). " +
        "Use this as the starting point to discover available applications.")]
    public async Task<string> GetApplications(
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetApplicationsAsync(ResolveDomainId(domainId), cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get full details of a specific application: name, description, technologies, " +
        "portfolio scores (Software Health, Cloud Readiness, Green, Open-Source risks), " +
        "last analysis date, and configuration metadata.")]
    public async Task<string> GetApplication(
        [Description("The Highlight application ID (obtained from GetApplications).")] int applicationId,
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetApplicationAsync(ResolveDomainId(domainId), applicationId, cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get all analysis results (snapshots) for an application. " +
        "Each result represents one analysis run with its date and all metric scores. " +
        "Use the returned resultId with GetApplicationSnapshot for full metric details.")]
    public async Task<string> GetApplicationResults(
        [Description("The Highlight application ID.")] int applicationId,
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetApplicationResultsAsync(ResolveDomainId(domainId), applicationId, cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get the full metric details of a specific analysis snapshot for an application. " +
        "Returns all software health scores, cloud readiness indicators, green metrics, " +
        "open-source risk details, and technology breakdown for that analysis run.")]
    public async Task<string> GetApplicationSnapshot(
        [Description("The Highlight application ID.")] int applicationId,
        [Description("The application result (snapshot) ID, obtained from GetApplicationResults.")] int applicationResultId,
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetApplicationSnapshotAsync(
                ResolveDomainId(domainId), applicationId, applicationResultId, cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get the top risk alerts for a specific application. " +
        "Returns the most critical health factor violations, security issues, " +
        "and technical debt hotspots detected in the last analysis.")]
    public async Task<string> GetApplicationAlerts(
        [Description("The Highlight application ID.")] int applicationId,
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetApplicationAlertsAsync(ResolveDomainId(domainId), applicationId, cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get technical debt effort (in person-days) for a specific application, " +
        "aggregated and broken down by debt category (architecture, code quality, documentation, etc.). " +
        "Useful for prioritization and remediation planning.")]
    public async Task<string> GetApplicationTechnicalDebt(
        [Description("The Highlight application ID.")] int applicationId,
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetApplicationTechnicalDebtAsync(ResolveDomainId(domainId), applicationId, cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get third-party (open-source) components used by a specific application. " +
        "Returns component names, versions, licenses, and associated CVE vulnerability counts.")]
    public async Task<string> GetApplicationThirdParty(
        [Description("The Highlight application ID.")] int applicationId,
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetApplicationThirdPartyAsync(ResolveDomainId(domainId), applicationId, cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get CVE/vulnerability information aggregated for a specific application. " +
        "Returns severity breakdown (critical, high, medium, low), total vulnerability count, " +
        "and the most affected open-source components.")]
    public async Task<string> GetApplicationVulnerabilities(
        [Description("The Highlight application ID.")] int applicationId,
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetApplicationVulnerabilitiesAsync(ResolveDomainId(domainId), applicationId, cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get cloud migration recommendation for a specific application. " +
        "Includes recommended target cloud platforms (AWS, Azure, GCP, IBM), " +
        "migration strategy (rehost/refactor/rearchitect/replace), and confidence score.")]
    public async Task<string> GetApplicationCloudRecommendation(
        [Description("The Highlight application ID.")] int applicationId,
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetApplicationCloudRecommendationAsync(ResolveDomainId(domainId), applicationId, cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get cloud containerization (Docker/Kubernetes) readiness assessment for a specific application. " +
        "Returns detected containerization blockers and compatibility indicators.")]
    public async Task<string> GetApplicationContainerization(
        [Description("The Highlight application ID.")] int applicationId,
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetApplicationContainerizationAsync(ResolveDomainId(domainId), applicationId, cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get transferability assessment for a specific application: " +
        "how easy it is to transfer maintenance or outsource the application, " +
        "based on code documentation, complexity, and technology factors.")]
    public async Task<string> GetApplicationTransferability(
        [Description("The Highlight application ID.")] int applicationId,
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetApplicationTransferabilityAsync(ResolveDomainId(domainId), applicationId, cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get current goal tracking status for a specific application. " +
        "Shows progress toward quality, security, and health goals defined by the team, " +
        "with current values and target thresholds.")]
    public async Task<string> GetApplicationGoalTracking(
        [Description("The Highlight application ID.")] int applicationId,
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetApplicationGoalTrackingAsync(ResolveDomainId(domainId), applicationId, cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get tags assigned to a specific application. " +
        "Tags are used for categorization, portfolio filtering, and segmentation.")]
    public async Task<string> GetApplicationTags(
        [Description("The Highlight application ID.")] int applicationId,
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetApplicationTagsAsync(ResolveDomainId(domainId), applicationId, cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get technology keywords detected in the source code of a specific application. " +
        "Returns a list of technologies (languages, frameworks, tools) found during analysis.")]
    public async Task<string> GetApplicationKeywords(
        [Description("The Highlight application ID.")] int applicationId,
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetApplicationKeywordsAsync(ResolveDomainId(domainId), applicationId, cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get segmentation details for a specific application, " +
        "showing which segment groups and segments the application belongs to.")]
    public async Task<string> GetApplicationSegmentations(
        [Description("The Highlight application ID.")] int applicationId,
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetApplicationSegmentationsAsync(ResolveDomainId(domainId), applicationId, cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get the dependency tree for a specific application (external library dependencies). " +
        "Returns the list of direct and transitive dependencies with versions.")]
    public async Task<string> GetApplicationDependencies(
        [Description("The Highlight application ID.")] int applicationId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetDependenciesByApplicationAsync(applicationId, cancellationToken);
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

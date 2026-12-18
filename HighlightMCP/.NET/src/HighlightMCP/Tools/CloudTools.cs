using System.ComponentModel;
using System.Text.Json;
using HighlightMCP.ApiClient;
using HighlightMCP.Configuration;
using Microsoft.Extensions.Options;
using ModelContextProtocol.Server;

namespace HighlightMCP.Tools;

/// <summary>
/// MCP tools for cloud readiness, containerization, and cloud migration analysis.
/// </summary>
[McpServerToolType]
public sealed class CloudTools(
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
        "Get cloud readiness data for all applications in a domain. " +
        "Returns aggregated Cloud Readiness scores, migration effort estimates, " +
        "and cloud suitability breakdown across AWS, Azure, GCP, and IBM Cloud.")]
    public async Task<string> GetCloudData(
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetCloudDataAsync(ResolveDomainId(domainId), cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get cloud containerization (Docker/Kubernetes) readiness for all applications in a domain. " +
        "Returns containerization scores, blocking patterns detected (e.g., file-system access, " +
        "hardcoded IPs, session state), and per-application container readiness.")]
    public async Task<string> GetCloudContainerization(
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetCloudContainerizationAsync(ResolveDomainId(domainId), cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get cloud readiness pattern requirements for a domain. " +
        "Returns the list of cloud compatibility patterns checked during analysis " +
        "and the count of applications that satisfy each pattern.")]
    public async Task<string> GetCloudRequirements(
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetCloudRequirementsAsync(ResolveDomainId(domainId), cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get transferability data for all applications in a domain via the cloud module. " +
        "Transferability measures how easy it is to move or outsource an application's maintenance.")]
    public async Task<string> GetCloudTransferability(
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetCloudTransferabilityAsync(ResolveDomainId(domainId), cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get all cloud readiness pattern definitions used by Highlight. " +
        "Each pattern corresponds to a specific cloud compatibility check " +
        "(e.g., stateless design, externalized configuration, health endpoints). " +
        "Use this to understand what the Cloud Readiness score is based on.")]
    public async Task<string> GetCloudPatterns(CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetCloudPatternsAsync(cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get cloud containerization readiness for a specific application. " +
        "Returns detailed containerization blockers found in source code, " +
        "with the file locations and specific pattern violations.")]
    public async Task<string> GetApplicationContainerizationDetails(
        [Description("The Highlight application ID.")] int applicationId,
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetApplicationContainerizationAsync(
                ResolveDomainId(domainId), applicationId, cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get cloud migration recommendation for a specific application. " +
        "Provides a recommended migration strategy (Rehost / Refactor / Rearchitect / Replace / Retire), " +
        "target cloud platforms, and estimated migration complexity.")]
    public async Task<string> GetApplicationCloudMigrationPlan(
        [Description("The Highlight application ID.")] int applicationId,
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetApplicationCloudRecommendationAsync(
                ResolveDomainId(domainId), applicationId, cancellationToken);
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

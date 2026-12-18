using System.ComponentModel;
using System.Text.Json;
using HighlightMCP.ApiClient;
using HighlightMCP.Configuration;
using Microsoft.Extensions.Options;
using ModelContextProtocol.Server;

namespace HighlightMCP.Tools;

/// <summary>
/// MCP tools for third-party components, open-source libraries, frameworks, and vulnerabilities.
/// </summary>
[McpServerToolType]
public sealed class ComponentTools(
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
        "Get the full third-party (open-source) component catalog for a domain. " +
        "Returns all detected OSS libraries with their names, versions, licenses, " +
        "vulnerability counts, and the applications that use them.")]
    public async Task<string> GetThirdPartyComponents(
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetThirdPartyComponentsAsync(ResolveDomainId(domainId), cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get the component catalog for a domain. " +
        "Includes a consolidated view of all open-source components detected across " +
        "all applications, with usage frequency, license risks, and CVE exposure.")]
    public async Task<string> GetComponentCatalog(
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetComponentCatalogAsync(ResolveDomainId(domainId), cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get all components (including custom/internal) detected in a domain. " +
        "More complete than GetThirdPartyComponents — includes both OSS and proprietary reused components.")]
    public async Task<string> GetDomainComponents(
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetDomainComponentsAsync(ResolveDomainId(domainId), cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get the version history and CVE/license timeline for a specific component. " +
        "Returns how vulnerability exposure and license risk has changed over component versions.")]
    public async Task<string> GetComponentTimeline(
        [Description("The component ID (from GetThirdPartyComponents or GetComponentCatalog).")] int componentId,
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetComponentTimelineAsync(ResolveDomainId(domainId), componentId, cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get all frameworks and technology stacks detected in a domain. " +
        "Returns aggregated framework usage across applications with version information, " +
        "EOL status, and security risk indicators.")]
    public async Task<string> GetFrameworks(
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetFrameworksAsync(ResolveDomainId(domainId), cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get aggregated framework description data for a domain. " +
        "Returns component descriptions and enrichment data contributed by the team, " +
        "including custom categorization and business context for frameworks.")]
    public async Task<string> GetFrameworkDescriptions(
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetFrameworkDescriptionsAsync(ResolveDomainId(domainId), cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get the license catalog for a domain: all detected licenses used by open-source " +
        "components, with their risk category (permissive, weak copyleft, strong copyleft, etc.) " +
        "and the number of components and applications affected.")]
    public async Task<string> GetLicenses(
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetLicensesAsync(ResolveDomainId(domainId), cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get license risk profiles defined for a domain. " +
        "Profiles classify licenses into risk tiers (approved, review required, forbidden) " +
        "according to organizational policy.")]
    public async Task<string> GetLicenseProfiles(
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetLicenseProfilesAsync(ResolveDomainId(domainId), cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get all available health (software quality) pattern definitions used by Highlight. " +
        "Each pattern corresponds to a specific software health check (e.g., code duplication, " +
        "complexity, documentation coverage). Use this to understand what the Software Health score measures.")]
    public async Task<string> GetHealthPatterns(CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetHealthPatternsAsync(cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get all object links for a specific application, showing its relationships " +
        "with other applications in the domain (integrations, API calls, shared libraries).")]
    public async Task<string> GetApplicationLinks(
        [Description("The Highlight application ID.")] int applicationId,
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetLinksByApplicationAsync(ResolveDomainId(domainId), applicationId, cancellationToken);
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

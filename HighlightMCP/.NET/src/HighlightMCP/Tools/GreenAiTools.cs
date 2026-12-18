using System.ComponentModel;
using System.Text.Json;
using HighlightMCP.ApiClient;
using HighlightMCP.Configuration;
using Microsoft.Extensions.Options;
using ModelContextProtocol.Server;

namespace HighlightMCP.Tools;

/// <summary>
/// MCP tools for Green coding metrics and AI strategy / agentic readiness analysis.
/// </summary>
[McpServerToolType]
public sealed class GreenAiTools(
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
    // Green Coding
    // -----------------------------------------------------------------------

    [McpServerTool]
    [Description(
        "Get green coding metrics for all applications in a domain. " +
        "Returns the Green Index score, estimated CO2 equivalent, energy consumption, " +
        "and the main green coding issues identified (inefficient algorithms, resource waste, etc.). " +
        "Use this to assess the environmental footprint of the software portfolio.")]
    public async Task<string> GetGreenData(
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetGreenDataAsync(ResolveDomainId(domainId), cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get green coding metrics for a specific application. " +
        "Returns the Green Index, estimated environmental impact, " +
        "and the specific green coding anti-patterns detected in the source code.")]
    public async Task<string> GetApplicationGreenMetrics(
        [Description("The Highlight application ID.")] int applicationId,
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetGreenApplicationDataAsync(ResolveDomainId(domainId), applicationId, cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get green coding requirements (pattern evaluation results) for a domain. " +
        "Returns how many applications pass or fail each green coding pattern check.")]
    public async Task<string> GetGreenRequirements(
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetGreenRequirementsAsync(ResolveDomainId(domainId), cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get all green coding pattern definitions used by Highlight. " +
        "Each pattern describes a specific energy-efficiency or sustainability check " +
        "(e.g., avoid blocking I/O, reduce memory allocations, optimize loops). " +
        "Use this to understand what the Green Index score measures.")]
    public async Task<string> GetGreenPatterns(CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetGreenPatternsAsync(cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    // -----------------------------------------------------------------------
    // AI Strategy / Agentic Readiness
    // -----------------------------------------------------------------------

    [McpServerTool]
    [Description(
        "Get AI strategy opportunities for all applications in a domain. " +
        "Identifies which applications and code areas are candidates for AI-assisted " +
        "development, code generation, or agentic automation. " +
        "Returns an opportunity score and the specific AI-applicable patterns found.")]
    public async Task<string> GetAiOpportunities(
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetAiOpportunitiesAsync(ResolveDomainId(domainId), cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get AI strategy opportunities for a specific application. " +
        "Returns detailed AI applicability assessment: which parts of the code are suitable " +
        "for AI-assisted refactoring, test generation, or agentic task execution.")]
    public async Task<string> GetApplicationAiOpportunities(
        [Description("The Highlight application ID.")] int applicationId,
        [Description("Highlight domain ID. Omit to use DefaultDomainId from configuration.")] int? domainId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetAiOpportunitiesByApplicationAsync(
                ResolveDomainId(domainId), applicationId, cancellationToken);
        }
        catch (Exception ex) { return Error(ex); }
    }

    [McpServerTool]
    [Description(
        "Get all AI strategy pattern definitions used by Highlight. " +
        "Each pattern describes a specific characteristic that makes code more or less " +
        "suitable for AI-assisted development (e.g., test coverage, code modularity, " +
        "naming conventions, comment density). " +
        "Use this to understand what the AI Readiness score measures.")]
    public async Task<string> GetAiPatterns(CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetAiPatternsAsync(cancellationToken);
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

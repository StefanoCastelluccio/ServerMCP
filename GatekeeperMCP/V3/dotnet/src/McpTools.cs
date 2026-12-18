using System.ComponentModel;
using System.Text.Json;
using ModelContextProtocol.Server;

namespace CastGatekeeperMcp;

/// <summary>
/// All 28 MCP tools exposed by the CAST Gatekeeper server.
///
/// Groups:
///  1. Domain &amp; Application Structure
///  2. Health Results &amp; Quality Metrics
///  3. Engineering Resources – Violations &amp; Components
///  4. Action Plan – Summary &amp; Issues
///  5. Action Plan Triggers  (GET / POST / PUT / DELETE)
///  6. Action Plan Recommendation  (GET / PUT + inject)
///  7. Quality Model Configuration
///  8. Quality Standards
///  9. Server &amp; User Management
/// 10. Search &amp; Reporting
/// </summary>
[McpServerToolType]
public sealed class CastTools(CastApiClient api)
{
    // ══════════════════════════════════════════════════════════════════════════
    //  1. Domain & Application Structure
    // ══════════════════════════════════════════════════════════════════════════

    [McpServerTool(Name = "list_domains")]
    [Description("Get all available domains (databases) in the CAST Dashboards instance")]
    public Task<string> ListDomains(CancellationToken ct)
        => api.GetAsync("/", ct: ct);

    [McpServerTool(Name = "get_domain_info")]
    [Description("Get detailed information about a specific domain including applications, systems, and configuration")]
    public Task<string> GetDomainInfo(
        [Description("Domain name (e.g., AAD, AED)")] string domain,
        CancellationToken ct)
        => api.GetAsync($"/{domain}", ct: ct);

    [McpServerTool(Name = "list_applications")]
    [Description("List all applications in a domain")]
    public Task<string> ListApplications(
        [Description("Domain name")] string domain,
        CancellationToken ct)
        => api.GetAsync($"/{domain}/applications", ct: ct);

    [McpServerTool(Name = "get_application")]
    [Description("Get detailed information about a specific application")]
    public Task<string> GetApplication(
        [Description("Domain name")] string domain,
        [Description("Application ID")] string applicationId,
        CancellationToken ct)
        => api.GetAsync($"/{domain}/applications/{applicationId}", ct: ct);

    [McpServerTool(Name = "list_snapshots")]
    [Description("List all snapshots (analysis points) for an application")]
    public Task<string> ListSnapshots(
        [Description("Domain name")] string domain,
        [Description("Application ID")] string applicationId,
        CancellationToken ct)
        => api.GetAsync($"/{domain}/applications/{applicationId}/snapshots", ct: ct);

    [McpServerTool(Name = "get_snapshot")]
    [Description("Get detailed information about a specific snapshot including violations, components, and metrics")]
    public Task<string> GetSnapshot(
        [Description("Domain name")] string domain,
        [Description("Application ID")] string applicationId,
        [Description("Snapshot ID")] string snapshotId,
        CancellationToken ct)
        => api.GetAsync($"/{domain}/applications/{applicationId}/snapshots/{snapshotId}", ct: ct);

    // ══════════════════════════════════════════════════════════════════════════
    //  Health Results & Quality Metrics
    // ══════════════════════════════════════════════════════════════════════════

    [McpServerTool(Name = "get_health_results")]
    [Description("Get assessment results (health metrics) for applications. Returns quality indicators, sizing measures, and business criteria grades.")]
    public Task<string> GetHealthResults(
        [Description("Domain name")] string domain,
        [Description("Application ID (omit to get results for all applications)")] string? applicationId = null,
        [Description("Snapshot ID (omit for latest snapshot)")] string? snapshotId = null,
        [Description("Quality indicators: business-criteria, technical-criteria, quality-rules (comma-separated)")] string? qualityIndicators = null,
        [Description("Sizing measures: technical-size-measures, functional-weight-measures (comma-separated)")] string? sizingMeasures = null,
        [Description("Extra options: violationRatio, evolutionSummary, categories, aggregators (comma-separated)")] string? select = null,
        CancellationToken ct = default)
    {
        var endpoint = (applicationId, snapshotId) switch
        {
            (not null, not null) => $"/{domain}/applications/{applicationId}/snapshots/{snapshotId}/results",
            (not null, null)     => $"/{domain}/applications/{applicationId}/results",
            _                    => $"/{domain}/results"
        };

        return api.GetAsync(endpoint, Params(
            ("quality-indicators", qualityIndicators),
            ("sizing-measures",    sizingMeasures),
            ("select",             select)), ct);
    }

    [McpServerTool(Name = "get_quality_indicators")]
    [Description("Get quality indicators (business criteria, technical criteria, quality rules) for an application snapshot")]
    public Task<string> GetQualityIndicators(
        [Description("Domain name")] string domain,
        [Description("Application ID")] string applicationId,
        [Description("Snapshot ID")] string snapshotId,
        [Description("Comma-separated metric IDs (e.g., 60017 for TQI, 60012 for Changeability)")] string? metricIds = null,
        CancellationToken ct = default)
        => api.GetAsync(
            $"/{domain}/applications/{applicationId}/snapshots/{snapshotId}/results",
            Params(("quality-indicators", metricIds)), ct);

    // ══════════════════════════════════════════════════════════════════════════
    //  3. Engineering Resources – Violations & Components
    // ══════════════════════════════════════════════════════════════════════════

    [McpServerTool(Name = "get_violations")]
    [Description("Get violations (failed quality rule checks) for an application snapshot with optional filtering")]
    public Task<string> GetViolations(
        [Description("Domain name")] string domain,
        [Description("Application ID")] string applicationId,
        [Description("Snapshot ID")] string snapshotId,
        [Description("Filter by rule pattern ID or name (e.g., 7424 or rule-pattern=(7156,8294))")] string? rulePattern = null,
        [Description("Filter by technology (e.g., JEE, .NET, SQL)")] string? technologies = null,
        [Description("Filter by violation status: added | updated | unchanged")] string? status = null,
        [Description("Health factor ID to add Propagation Risk Index to results (e.g., 60016 for Security)")] string? businessCriterion = null,
        [Description("Pagination: first row (1-based, default 1)")] int? startRow = null,
        [Description("Pagination: maximum rows to return (default 10)")] int? nbRows = null,
        CancellationToken ct = default)
        => api.GetAsync(
            $"/{domain}/applications/{applicationId}/snapshots/{snapshotId}/violations",
            Params(
                ("rule-pattern",       rulePattern),
                ("technologies",       technologies),
                ("status",             status),
                ("business-criterion", businessCriterion),
                ("startRow",           startRow?.ToString()),
                ("nbRows",             nbRows?.ToString())), ct);

    [McpServerTool(Name = "get_components")]
    [Description("Get components (code artifacts) for an application snapshot filtered by health factor")]
    public Task<string> GetComponents(
        [Description("Domain name")] string domain,
        [Description("Application ID")] string applicationId,
        [Description("Snapshot ID")] string snapshotId,
        [Description("Health factor ID (e.g., 60013 = Robustness, 60014 = Efficiency, 60016 = Security, 60017 = TQI)")] string healthFactorId,
        [Description("Pagination: first row")] int? startRow = null,
        [Description("Pagination: maximum rows to return")] int? nbRows = null,
        CancellationToken ct = default)
        => api.GetAsync(
            $"/{domain}/applications/{applicationId}/snapshots/{snapshotId}/components/{healthFactorId}",
            Params(
                ("startRow", startRow?.ToString()),
                ("nbRows",   nbRows?.ToString())), ct);

    [McpServerTool(Name = "get_transactions")]
    [Description("Get transactions (end-to-end execution paths) for an application snapshot, optionally filtered by health factor or violation status")]
    public Task<string> GetTransactions(
        [Description("Domain name")] string domain,
        [Description("Application ID")] string applicationId,
        [Description("Snapshot ID")] string snapshotId,
        [Description("Business criterion ID for Transaction Risk Index (default: 60017 = TQI). Values: 60013, 60014, 60016, 60017")] string? businessCriterionId = null,
        [Description("Filter by violation status: added | updated | unchanged")] string? status = null,
        [Description("Filter by criticality: true (critical violations only) | false (non-critical only)")] bool? critical = null,
        [Description("Pagination: first row (default 1)")] int? startRow = null,
        [Description("Pagination: maximum rows to return (default 10)")] int? nbRows = null,
        CancellationToken ct = default)
    {
        var endpoint = businessCriterionId is not null
            ? $"/{domain}/applications/{applicationId}/snapshots/{snapshotId}/transactions/{businessCriterionId}"
            : $"/{domain}/applications/{applicationId}/snapshots/{snapshotId}/transactions";

        return api.GetAsync(endpoint, Params(
            ("status",   status),
            ("critical", critical?.ToString().ToLowerInvariant()),
            ("startRow", startRow?.ToString()),
            ("nbRows",   nbRows?.ToString())), ct);
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  4. Action Plan – Summary & Issues
    // ══════════════════════════════════════════════════════════════════════════

    [McpServerTool(Name = "get_action_plan")]
    [Description("Get action plan summary showing remediation statistics and sample objects per rule")]
    public Task<string> GetActionPlan(
        [Description("Domain name")] string domain,
        [Description("Application ID")] string applicationId,
        [Description("Snapshot ID")] string snapshotId,
        [Description("Filter by issue status: added | pending | solved")] string? status = null,
        [Description("Filter by rule pattern ID(s) (e.g., rule-pattern=(7156,8294))")] string? rulePattern = null,
        [Description("Filter by tag value (e.g., tag=(low,high))")] string? tag = null,
        [Description("Filter by comment value")] string? comment = null,
        [Description("Filter by component full name (substring)")] string? objectFullName = null,
        [Description("Number of sample objects to return per rule (default 5)")] int? objectSamples = null,
        CancellationToken ct = default)
        => api.GetAsync(
            $"/{domain}/applications/{applicationId}/snapshots/{snapshotId}/action-plan/summary",
            Params(
                ("status",          status),
                ("rule-pattern",    rulePattern),
                ("tag",             tag),
                ("comment",         comment),
                ("object-fullname", objectFullName),
                ("objectSamples",   objectSamples?.ToString())), ct);

    [McpServerTool(Name = "get_action_plan_issues")]
    [Description("Get individual action plan issues (violations with a remedial action) for an application snapshot")]
    public Task<string> GetActionPlanIssues(
        [Description("Domain name")] string domain,
        [Description("Application ID")] string applicationId,
        [Description("Snapshot ID")] string snapshotId,
        [Description("Filter by rule pattern ID(s)")] string? rulePattern = null,
        [Description("Filter by issue status: added | pending | solved")] string? status = null,
        [Description("Filter by tag value")] string? tag = null,
        [Description("Filter by comment value")] string? comment = null,
        [Description("Filter by component full name (substring)")] string? objectFullName = null,
        [Description("Pagination: first row (default 1)")] int? startRow = null,
        [Description("Pagination: maximum rows to return (default 10)")] int? nbRows = null,
        CancellationToken ct = default)
        => api.GetAsync(
            $"/{domain}/applications/{applicationId}/snapshots/{snapshotId}/action-plan/issues",
            Params(
                ("rule-pattern",    rulePattern),
                ("status",          status),
                ("tag",             tag),
                ("comment",         comment),
                ("object-fullname", objectFullName),
                ("startRow",        startRow?.ToString()),
                ("nbRows",          nbRows?.ToString())), ct);

    // ══════════════════════════════════════════════════════════════════════════
    //  5. Action Plan Triggers
    //
    //  A trigger links a rule pattern to a remedial action. When active, ALL
    //  violations of that rule are automatically added to the action plan at
    //  the next snapshot. Requires QUALITY_AUTOMATION_MANAGER role for writes.
    // ══════════════════════════════════════════════════════════════════════════

    [McpServerTool(Name = "get_action_plan_triggers")]
    [Description(
        "Get action plan triggers applicable in the next snapshot. " +
        "Each trigger automatically adds all violations of a rule to the action plan.")]
    public Task<string> GetActionPlanTriggers(
        [Description("Domain name")] string domain,
        [Description("Application ID")] string applicationId,
        [Description("Snapshot ID")] string snapshotId,
        [Description("Filter by rule pattern ID(s)")] string? rulePattern = null,
        CancellationToken ct = default)
        => api.GetAsync(
            $"/{domain}/applications/{applicationId}/snapshots/{snapshotId}/action-plan/triggers",
            Params(("rule-pattern", rulePattern)), ct);

    [McpServerTool(Name = "create_action_plan_triggers")]
    [Description(
        "Create action plan triggers for an application. " +
        "Each trigger will automatically add all violations of the specified rule to the action plan at the next snapshot. " +
        "Requires QUALITY_AUTOMATION_MANAGER role.\n\n" +
        "Payload example:\n" +
        "[{\"rulePattern\":{\"href\":\"DOMAIN/rule-patterns/7424\"},\"remedialActionPattern\":{\"tag\":\"high\",\"comment\":\"Fix in sprint 24\"},\"active\":true}]")]
    public Task<string> CreateActionPlanTriggers(
        [Description("Domain name")] string domain,
        [Description("Application ID")] string applicationId,
        [Description(
            "JSON array of trigger objects. Each object requires: " +
            "rulePattern.href (e.g. DOMAIN/rule-patterns/7424), " +
            "remedialActionPattern with tag and/or comment, " +
            "active (boolean). " +
            "Example: [{\"rulePattern\":{\"href\":\"DOMAIN/rule-patterns/7424\"},\"remedialActionPattern\":{\"tag\":\"high\",\"comment\":\"Fix ASAP\"},\"active\":true}]")] string triggersJson,
        CancellationToken ct)
        => api.PostAsync($"/{domain}/applications/{applicationId}/action-plan/triggers", triggersJson, ct);

    [McpServerTool(Name = "update_action_plan_triggers")]
    [Description(
        "Update existing action plan triggers for an application. " +
        "Requires QUALITY_AUTOMATION_MANAGER role.\n\n" +
        "Payload example:\n" +
        "[{\"rulePattern\":{\"href\":\"DOMAIN/rule-patterns/7424\"},\"remedialActionPattern\":{\"tag\":\"low\",\"comment\":\"Deferred\"},\"active\":false}]")]
    public Task<string> UpdateActionPlanTriggers(
        [Description("Domain name")] string domain,
        [Description("Application ID")] string applicationId,
        [Description(
            "JSON array of trigger objects to update (same format as create). " +
            "Example: [{\"rulePattern\":{\"href\":\"DOMAIN/rule-patterns/7424\"},\"remedialActionPattern\":{\"tag\":\"moderate\",\"comment\":\"Updated\"},\"active\":false}]")] string triggersJson,
        CancellationToken ct)
        => api.PutAsync($"/{domain}/applications/{applicationId}/action-plan/triggers", triggersJson, ct);

    [McpServerTool(Name = "delete_action_plan_triggers")]
    [Description(
        "Remove action plan triggers for an application. " +
        "Requires QUALITY_AUTOMATION_MANAGER role.\n\n" +
        "Payload example:\n" +
        "[{\"rulePattern\":{\"href\":\"DOMAIN/rule-patterns/7424\"}}]")]
    public Task<string> DeleteActionPlanTriggers(
        [Description("Domain name")] string domain,
        [Description("Application ID")] string applicationId,
        [Description(
            "JSON array identifying triggers to remove, each with a rulePattern.href. " +
            "Example: [{\"rulePattern\":{\"href\":\"DOMAIN/rule-patterns/7424\"}}]")] string rulePatternRefsJson,
        CancellationToken ct)
        => api.DeleteAsync($"/{domain}/applications/{applicationId}/action-plan/triggers", rulePatternRefsJson, ct);

    // ══════════════════════════════════════════════════════════════════════════
    //  6. Action Plan Recommendation
    //
    //  Calculates the optimal set of violations to fix in order to reach a
    //  quality target. Requires QUALITY_MANAGER role for writes.
    // ══════════════════════════════════════════════════════════════════════════

    [McpServerTool(Name = "get_action_plan_recommendation")]
    [Description(
        "Calculate a recommended action plan to reach a quality score target for an application, " +
        "without applying it. Returns the list of rules and violations to fix. " +
        "Returns an error if the target is already reached. " +
        "Requires QUALITY_MANAGER role.")]
    public Task<string> GetActionPlanRecommendation(
        [Description("Domain name")] string domain,
        [Description("Application ID")] string applicationId,
        [Description("Business criterion ID to improve (default: 60017 = Total Quality Index)")] int? qualityIndicator = null,
        [Description("Score type: grade (1.0–4.0) | compliance (0.0–1.0)")] string? scoreType = null,
        [Description(
            "Optimization goal: " +
            "reach-score-minimizing-violations | " +
            "reach-score-minimizing-effort | " +
            "reach-violations-count-maximizing-score | " +
            "reach-total-effort-maximizing-score")] string? goal = null,
        [Description("Target value: a grade (e.g. 3.0), compliance score (e.g. 0.8), violation count, or effort in minutes")] double? target = null,
        [Description("If true, include current action plan issues in the recommendation")] bool? append = null,
        CancellationToken ct = default)
        => api.GetAsync(
            $"/{domain}/applications/{applicationId}/action-plan-recommendation",
            Params(
                ("quality-indicator", qualityIndicator?.ToString()),
                ("score-type",        scoreType),
                ("goal",              goal),
                ("target",            target?.ToString()),
                ("append",            append?.ToString().ToLowerInvariant())), ct);

    [McpServerTool(Name = "apply_action_plan_recommendation")]
    [Description(
        "Calculate a recommended action plan and automatically create the action plan issues to reach a quality target. " +
        "WARNING: if append=true, ALL current action plan issues are removed and replaced. " +
        "Returns an error if the target is already reached. " +
        "Requires QUALITY_MANAGER role.")]
    public Task<string> ApplyActionPlanRecommendation(
        [Description("Domain name")] string domain,
        [Description("Application ID")] string applicationId,
        [Description("Business criterion ID to improve (default: 60017 = Total Quality Index)")] int? qualityIndicator = null,
        [Description("Score type: grade (1.0–4.0) | compliance (0.0–1.0)")] string? scoreType = null,
        [Description(
            "Optimization goal: " +
            "reach-score-minimizing-violations | " +
            "reach-score-minimizing-effort | " +
            "reach-violations-count-maximizing-score | " +
            "reach-total-effort-maximizing-score")] string? goal = null,
        [Description("Target value: a grade, compliance score, violation count, or effort in minutes")] double? target = null,
        [Description("If false (default), new issues are appended. If true, the current action plan is cleared first.")] bool? append = null,
        CancellationToken ct = default)
    {
        var body = BuildJsonObject(
            ("quality-indicator", (object?)qualityIndicator),
            ("score-type",        (object?)scoreType),
            ("goal",              (object?)goal),
            ("target",            (object?)target),
            ("append",            (object?)append));

        return api.PutAsync($"/{domain}/applications/{applicationId}/action-plan-recommendation", body, ct);
    }

    [McpServerTool(Name = "inject_action_plan_remediations")]
    [Description(
        "Add action plan issues from a pre-computed list of remediations " +
        "(e.g. obtained from get_action_plan_recommendation). " +
        "The domain must be an Engineering domain (AED). " +
        "Requires QUALITY_MANAGER role.\n\n" +
        "Payload example:\n" +
        "[{\"rulePattern\":{\"href\":\"AED/rule-patterns/7438\"},\"remedialAction\":{\"tag\":\"high\",\"comment\":\"Recommended fix\"},\"number\":3}]")]
    public Task<string> InjectActionPlanRemediations(
        [Description("Domain name (must be an Engineering domain, AED)")] string domain,
        [Description("Application ID")] string applicationId,
        [Description(
            "JSON array of remediations. Each object requires: " +
            "rulePattern.href, remedialAction (tag and/or comment), number (violations to add). " +
            "Example: [{\"rulePattern\":{\"href\":\"AED/rule-patterns/7438\"},\"remedialAction\":{\"tag\":\"high\",\"comment\":\"Fix\"},\"number\":3}]")] string remediationsJson,
        CancellationToken ct)
        => api.PostAsync(
            $"/{domain}/applications/{applicationId}/action-plan/issues/recommendations",
            remediationsJson, ct);

    // ══════════════════════════════════════════════════════════════════════════
    //  7. Quality Model Configuration
    // ══════════════════════════════════════════════════════════════════════════

    [McpServerTool(Name = "get_configuration")]
    [Description("Get configuration snapshot content including quality model, sizing model, and background facts references")]
    public Task<string> GetConfiguration(
        [Description("Domain name")] string domain,
        [Description("Configuration snapshot ID")] string snapshotId,
        CancellationToken ct)
        => api.GetAsync($"/{domain}/configuration/snapshots/{snapshotId}", ct: ct);

    [McpServerTool(Name = "get_quality_rules")]
    [Description("Get quality rules configuration (patterns, thresholds, descriptions) for a configuration snapshot")]
    public Task<string> GetQualityRules(
        [Description("Domain name")] string domain,
        [Description("Configuration snapshot ID")] string snapshotId,
        [Description("Specific rule ID to retrieve (omit for all rules)")] string? ruleId = null,
        CancellationToken ct = default)
    {
        var endpoint = ruleId is not null
            ? $"/{domain}/quality-indicators/{ruleId}/snapshots/{snapshotId}"
            : $"/{domain}/configuration/snapshots/{snapshotId}/quality-rules";

        return api.GetAsync(endpoint, ct: ct);
    }

    [McpServerTool(Name = "get_rule_pattern")]
    [Description("Get detailed rule pattern information including rationale, remediation guidance, code samples, and quality standard mappings (CWE, OWASP, CISQ, ISO-5055)")]
    public Task<string> GetRulePattern(
        [Description("Domain name")] string domain,
        [Description("Rule pattern ID")] string ruleId,
        CancellationToken ct)
        => api.GetAsync($"/{domain}/rule-patterns/{ruleId}", ct: ct);

    // ══════════════════════════════════════════════════════════════════════════
    //  8. Quality Standards
    // ══════════════════════════════════════════════════════════════════════════

    [McpServerTool(Name = "get_quality_standards")]
    [Description(
        "Get quality standard references (CISQ, OWASP, CWE, ISO-5055, STIG, etc.) mapped to rules. " +
        "Provide either 'category' (to get all references in that standard) " +
        "or 'applicationId' (to get only standards with violations in that application).")]
    public Task<string> GetQualityStandards(
        [Description("Domain name")] string domain,
        [Description("Quality standard category (e.g., CISQ, OWASP-2017, CWE, ISO-5055)")] string? category = null,
        [Description("Application ID — returns only standards where violations exist")] string? applicationId = null,
        [Description("Snapshot ID — used together with applicationId to scope the query")] string? snapshotId = null,
        CancellationToken ct = default)
    {
        if (category is not null)
            return api.GetAsync($"/{domain}/quality-standards-categories/{category}", ct: ct);

        if (applicationId is not null)
        {
            var path = snapshotId is not null
                ? $"/{domain}/applications/{applicationId}/snapshots/{snapshotId}/quality-standards"
                : $"/{domain}/applications/{applicationId}/quality-standards";
            return api.GetAsync(path, ct: ct);
        }

        return Task.FromResult("Error: Provide at least one of 'category' or 'applicationId'.");
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  9. Server & User Management
    // ══════════════════════════════════════════════════════════════════════════

    [McpServerTool(Name = "get_server_info")]
    [Description("Get server status, memory usage, license information, and configuration")]
    public Task<string> GetServerInfo(CancellationToken ct)
        => api.GetAsync("/server", ct: ct);

    [McpServerTool(Name = "get_user_info")]
    [Description("Get current user information including roles and authorized applications")]
    public Task<string> GetUserInfo(
        [Description("Application name to check roles for (use $all for all applications)")] string? applicationName = null,
        [Description("Database type: AAD or ADG")] string? dbType = null,
        CancellationToken ct = default)
        => api.GetAsync("/user",
            Params(("application-name", applicationName), ("db-type", dbType)), ct);

    // ══════════════════════════════════════════════════════════════════════════
    //  10. Search & Reporting
    // ══════════════════════════════════════════════════════════════════════════

    [McpServerTool(Name = "search_components")]
    [Description("Search for components by name using the Lucene full-text index")]
    public Task<string> SearchComponents(
        [Description("Domain name")] string domain,
        [Description("Application ID")] string applicationId,
        [Description("Snapshot ID")] string snapshotId,
        [Description("Search term")] string word,
        [Description("Search mode: prefix (starts with) | term (contains)")] string? mode = null,
        [Description("Pagination: first row (default 1)")] int? startRow = null,
        [Description("Pagination: maximum rows to return (default 10)")] int? nbRows = null,
        CancellationToken ct = default)
        => api.GetAsync(
            $"/{domain}/applications/{applicationId}/snapshots/{snapshotId}/search-results",
            Params(
                ("items",    "components"),
                ("word",     word),
                ("mode",     mode),
                ("startRow", startRow?.ToString()),
                ("nbRows",   nbRows?.ToString())), ct);

    [McpServerTool(Name = "get_findings_report")]
    [Description("Generate a detailed findings report with violations, rule descriptions, and optional source code fragments")]
    public Task<string> GetFindingsReport(
        [Description("Domain name")] string domain,
        [Description("Application ID")] string applicationId,
        [Description("Comma-separated business criteria IDs (e.g., 60017 for TQI). Structures the report by Business Criterion / Rule")] string? businessCriteria = null,
        [Description("Quality standard filter (e.g., ISO-5055, CISQ). Structures the report by Standard / Rule")] string? qualityStandards = null,
        [Description("Quality categories filter (e.g., ISO-5055-Security,ISO-5055-Reliability). Structures the report by Category / Rule")] string? qualityCategories = null,
        [Description("Set to 'code-fragment' to include source code snippets in results")] string? select = null,
        [Description("Maximum findings per rule (default: 3; use 999999 for unlimited)")] int? findingsLimit = null,
        [Description("Number of context lines before/after each code bookmark (default: 0)")] int? surroundingLines = null,
        CancellationToken ct = default)
        => api.GetAsync(
            $"/{domain}/applications/{applicationId}/findings-report",
            Params(
                ("business-criteria",  businessCriteria),
                ("quality-standards",  qualityStandards),
                ("quality-categories", qualityCategories),
                ("select",             select),
                ("findings-limit",     findingsLimit?.ToString()),
                ("surrounding-lines",  surroundingLines?.ToString())), ct);

    // ══════════════════════════════════════════════════════════════════════════
    //  Private helpers
    // ══════════════════════════════════════════════════════════════════════════

    /// <summary>Builds a query-parameter dictionary, skipping null values.</summary>
    private static Dictionary<string, string?> Params(params (string Key, string? Value)[] pairs)
        => pairs
            .Where(p => p.Value is not null)
            .ToDictionary(p => p.Key, p => p.Value);

    /// <summary>
    /// Serialises non-null key-value pairs into a compact JSON object string.
    /// Returns null if all values are null (no body to send).
    /// </summary>
    private static string? BuildJsonObject(params (string Key, object? Value)[] pairs)
    {
        var dict = pairs
            .Where(p => p.Value is not null)
            .ToDictionary(p => p.Key, p => p.Value);

        return dict.Count > 0 ? JsonSerializer.Serialize(dict) : null;
    }
}

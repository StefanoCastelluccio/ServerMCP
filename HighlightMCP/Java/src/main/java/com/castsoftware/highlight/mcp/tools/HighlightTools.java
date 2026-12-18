package com.castsoftware.highlight.mcp.tools;

import static com.castsoftware.highlight.mcp.tools.ToolSupport.bodyOrEmpty;
import static com.castsoftware.highlight.mcp.tools.ToolSupport.map;

import java.util.Map;

import org.springframework.ai.tool.annotation.Tool;
import org.springframework.ai.tool.annotation.ToolParam;
import org.springframework.stereotype.Component;

import com.castsoftware.highlight.mcp.client.HighlightClient;

/**
 * Curated, read-only tools covering the main Highlight use cases: portfolio, technical debt, software health,
 * maintenance, third-party / open-source risk, cloud readiness, green coding and agentic (AI) readiness.
 *
 * <p>Every method returns the raw JSON answer of the Highlight REST API (or a JSON error document).
 */
@Component
public class HighlightTools {

    private static final String FILTERS = "Optional filters, e.g. {\"tagIds\":[12],\"technologyIds\":[\"Java\"],"
            + "\"campaignIds\":[3],\"segmentIds\":[5],\"domainIds\":[7],\"appClientRef\":[\"ref\"],"
            + "\"metricIds\":[1],\"hasResult\":\"scan\",\"applicationType\":[\"applicationMember\"]}";
    private static final String BODY_FILTER = "Optional application filter object, e.g. {\"tagIds\":[12],"
            + "\"technologyIds\":[\"Java\"],\"domainIds\":[7],\"campaignIds\":[3],\"segmentIds\":[5],"
            + "\"appClientRefs\":[\"ref\"],\"hasResult\":\"scan\"}. Empty = whole domain";
    private static final String DOMAIN = "Highlight domain (company) ID. Use the one of your company or of a sub-domain";
    private static final String APP = "Highlight application ID";

    private final HighlightClient c;

    public HighlightTools(HighlightClient client) {
        this.c = client;
    }

    // ================================================================== Portfolio / organisation

    @Tool(name = "highlight_get_domain", description = "Get a Highlight domain (company or sub-domain): name, hierarchy, settings.")
    public String getDomain(@ToolParam(description = DOMAIN) Long domainId) {
        return c.get("/domains/{domainId}", map("domainId", domainId), null);
    }

    @Tool(name = "highlight_list_subdomains", description = "List the sub-domains (children) of a domain. Use expand=true style detail via the optional 'expand' flag.")
    public String listSubdomains(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = "Expand details (true/false)", required = false) Boolean expand) {
        return c.get("/domains/{domainId}/domains", map("domainId", domainId), map("expand", expand));
    }

    @Tool(name = "highlight_get_company", description = "Get company information (name, license, settings) from a company ID.")
    public String getCompany(@ToolParam(description = "Company ID (same value as the root domain ID)") Long companyId) {
        return c.get("/companies/{companyId}", map("companyId", companyId), null);
    }

    @Tool(name = "highlight_list_applications", description = "List the applications of a domain (portfolio view) with their basic model. Supports filters by tag, technology, campaign, segment, client reference.")
    public String listApplications(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = FILTERS, required = false) Map<String, Object> filters) {
        return c.get("/domains/{domainId}/applications", map("domainId", domainId), filters);
    }

    @Tool(name = "highlight_get_application", description = "Get one application with its latest scores. Optional 'expand' adds detail (e.g. results).")
    public String getApplication(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = APP) Long applicationId,
            @ToolParam(description = "Optional query options: expand, maxEntryPerPage, pageOffset", required = false) Map<String, Object> options) {
        return c.get("/domains/{domainId}/applications/{applicationId}",
                map("domainId", domainId, "applicationId", applicationId), options);
    }

    @Tool(name = "highlight_get_application_by_client_ref", description = "Get one application from its client reference (the external ID set at creation).")
    public String getApplicationByClientRef(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = "Application client reference") String clientRef,
            @ToolParam(description = "Optional query options: expand, maxEntryPerPage, pageOffset", required = false) Map<String, Object> options) {
        return c.get("/domains/{domainId}/applications/clientref/{clientRef}",
                map("domainId", domainId, "clientRef", clientRef), options);
    }

    @Tool(name = "highlight_list_application_results", description = "List the scan/survey results (snapshots over time) of an application. Use it to get resultIds and see trends.")
    public String listApplicationResults(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = APP) Long applicationId) {
        return c.get("/domains/{domainId}/applications/{applicationId}/results",
                map("domainId", domainId, "applicationId", applicationId), null);
    }

    @Tool(name = "highlight_get_application_result", description = "Get the detail of one application result (scores for software health, cloud, green, open-source, etc.).")
    public String getApplicationResult(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = APP) Long applicationId,
            @ToolParam(description = "Result ID (from highlight_list_application_results)") Long resultId) {
        return c.get("/domains/{domainId}/applications/{applicationId}/results/{resultId}",
                map("domainId", domainId, "applicationId", applicationId, "resultId", resultId), null);
    }

    @Tool(name = "highlight_get_application_snapshot", description = "Get the full snapshot (all indicators) of an application result.")
    public String getApplicationSnapshot(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = APP) Long applicationId,
            @ToolParam(description = "Application result ID") Long applicationResultId) {
        return c.get("/domains/{domainId}/applications/{applicationId}/appResultSnapshot/{applicationResultId}",
                map("domainId", domainId, "applicationId", applicationId, "applicationResultId", applicationResultId), null);
    }

    @Tool(name = "highlight_get_application_tags", description = "List the tags attached to an application.")
    public String getApplicationTags(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = APP) Long applicationId) {
        return c.get("/domains/{domainId}/applications/{applicationId}/tags",
                map("domainId", domainId, "applicationId", applicationId), null);
    }

    @Tool(name = "highlight_get_application_segmentations", description = "Get the segmentation (business classification) values of an application.")
    public String getApplicationSegmentations(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = APP) Long applicationId) {
        return c.get("/domains/{domainId}/applications/{applicationId}/segmentations",
                map("domainId", domainId, "applicationId", applicationId), null);
    }

    @Tool(name = "highlight_list_domain_tags", description = "List the tags defined in a domain (filter by id, name or clientRef).")
    public String listDomainTags(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = "Optional query options: expand, id, name, clientRef", required = false) Map<String, Object> options) {
        return c.get("/domains/{domainId}/tags", map("domainId", domainId), options);
    }

    @Tool(name = "highlight_list_campaigns", description = "List the survey/assessment campaigns of a domain.")
    public String listCampaigns(@ToolParam(description = DOMAIN) Long domainId) {
        return c.get("/domains/{domainId}/campaigns", map("domainId", domainId), null);
    }

    @Tool(name = "highlight_list_segmentations", description = "List the segmentation group definitions of a domain, or the segment assignment of all applications when 'applications' is true.")
    public String listSegmentations(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = "true = return application segment assignments instead of definitions", required = false) Boolean applications,
            @ToolParam(description = FILTERS, required = false) Map<String, Object> filters) {
        if (Boolean.TRUE.equals(applications)) {
            return c.get("/domains/{domainId}/segmentations/applications", map("domainId", domainId), filters);
        }
        return c.get("/domains/{domainId}/segmentations", map("domainId", domainId), null);
    }

    @Tool(name = "highlight_top_applications", description = "Rank applications of a domain for a portfolio decision. metric = investResources | refactor | immediateAttention | risingStars.")
    public String topApplications(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = "investResources, refactor, immediateAttention or risingStars") String metric,
            @ToolParam(description = "Number of applications (default 5)", required = false) Integer limit,
            @ToolParam(description = "asc or desc (default asc)", required = false) String order,
            @ToolParam(description = BODY_FILTER, required = false) Map<String, Object> filter) {
        return c.post("/domains/{domainId}/metrics/top", map("domainId", domainId),
                map("metric", metric, "limit", limit, "order", order), bodyOrEmpty(filter));
    }

    // ================================================================== Software health, risks, maintenance

    @Tool(name = "highlight_domain_top_alerts", description = "Top 20 risk alerts (code insights) across a domain, by software health factor.")
    public String domainTopAlerts(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = "Max alerts (default 20)", required = false) Integer limit) {
        return c.get("/domains/{domainId}/alerts", map("domainId", domainId), map("limit", limit));
    }

    @Tool(name = "highlight_get_application_top_risks", description = "Top risks (code insights / alerts) of the latest result of an application.")
    public String applicationTopRisks(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = APP) Long applicationId) {
        return c.get("/domains/{domainId}/applications/{applicationId}/alerts",
                map("domainId", domainId, "applicationId", applicationId), null);
    }

    @Tool(name = "highlight_domain_technical_debt", description = "Technical debt effort (person-days) aggregated by health factor for a domain; supports filters.")
    public String domainTechnicalDebt(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = FILTERS, required = false) Map<String, Object> filters) {
        return c.get("/domains/{domainId}/technicalDebt/aggregated", map("domainId", domainId), filters);
    }

    @Tool(name = "highlight_application_technical_debt", description = "Technical debt effort (person-days) aggregated by health factor for one application.")
    public String applicationTechnicalDebt(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = APP) Long applicationId) {
        return c.get("/domains/{domainId}/applications/{applicationId}/technicalDebt/aggregated",
                map("domainId", domainId, "applicationId", applicationId), null);
    }

    @Tool(name = "highlight_domain_cwe_rules", description = "CWE weaknesses with the Highlight rules that detect them, aggregated for a domain (security view).")
    public String domainCweRules(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = FILTERS, required = false) Map<String, Object> filters) {
        return c.get("/domains/{domainId}/cwes/rules/aggregated", map("domainId", domainId), filters);
    }

    @Tool(name = "highlight_domain_keywords", description = "Most frequent keywords/technologies found in the latest results of a domain.")
    public String domainKeywords(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = FILTERS, required = false) Map<String, Object> filters) {
        return c.get("/domains/{domainId}/keyword", map("domainId", domainId), filters);
    }

    @Tool(name = "highlight_domain_goal_tracking", description = "Current goal tracking (KPI targets vs actuals) for a domain; set trend=true for the evolution over time.")
    public String domainGoalTracking(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = "true = return the trend instead of the current status", required = false) Boolean trend,
            @ToolParam(description = FILTERS, required = false) Map<String, Object> filters) {
        String path = Boolean.TRUE.equals(trend) ? "/domains/{domainId}/goaltracking/trend" : "/domains/{domainId}/goaltracking";
        return c.get(path, map("domainId", domainId), filters);
    }

    @Tool(name = "highlight_application_goal_tracking", description = "Goal tracking for one application; set trend=true for the evolution over time.")
    public String applicationGoalTracking(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = APP) Long applicationId,
            @ToolParam(description = "true = return the trend", required = false) Boolean trend) {
        String path = "/domains/{domainId}/applications/{applicationId}/goaltracking" + (Boolean.TRUE.equals(trend) ? "/trend" : "");
        return c.get(path, map("domainId", domainId, "applicationId", applicationId), null);
    }

    @Tool(name = "highlight_scan_processing_status", description = "Status of scan processing for a company: latest running summary, or the failed scans when 'failed' is true.")
    public String scanProcessingStatus(@ToolParam(description = "Company ID") Long companyId,
            @ToolParam(description = "true = failed scans detail", required = false) Boolean failed) {
        String path = Boolean.TRUE.equals(failed) ? "/domains/event/batch/complete/fail/{companyId}"
                : "/domains/event/batch/running/summary/latest/{companyId}";
        return c.get(path, map("companyId", companyId), null);
    }

    @Tool(name = "highlight_benchmark", description = "Highlight benchmark metrics (industry reference values to compare scores), or benchmark alerts when alerts=true.")
    public String benchmark(@ToolParam(description = "true = benchmark alerts", required = false) Boolean alerts) {
        return c.get(Boolean.TRUE.equals(alerts) ? "/benchmark/alerts" : "/benchmark", Map.of(), null);
    }

    // ================================================================== Third-party / open source risk

    @Tool(name = "highlight_application_third_parties", description = "Third-party components (open source and commercial) used by an application, with versions, licenses and CVEs.")
    public String applicationThirdParties(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = APP) Long applicationId) {
        return c.get("/domains/{domainId}/applications/{applicationId}/thirdparty",
                map("domainId", domainId, "applicationId", applicationId), null);
    }

    @Tool(name = "highlight_domain_third_parties", description = "Third-party components used across a domain (catalog level).")
    public String domainThirdParties(@ToolParam(description = DOMAIN) Long domainId) {
        return c.get("/domains/{domainId}/thirdparty", map("domainId", domainId), null);
    }

    @Tool(name = "highlight_domain_components", description = "Components (name, version, license, vulnerabilities, status) used in a domain; supports filters and projectName.")
    public String domainComponents(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = FILTERS + " plus optional projectName", required = false) Map<String, Object> filters) {
        return c.get("/domains/{domainId}/components", map("domainId", domainId), filters);
    }

    @Tool(name = "highlight_domain_vulnerabilities", description = "Known vulnerabilities (CVEs) found in third-party components of a domain. criticity filters the severity (e.g. critical, high).")
    public String domainVulnerabilities(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = "Optional severity filter", required = false) String criticity,
            @ToolParam(description = BODY_FILTER, required = false) Map<String, Object> filter) {
        return c.post("/domains/{domainId}/vulnerabilities", map("domainId", domainId), map("criticity", criticity), bodyOrEmpty(filter));
    }

    @Tool(name = "highlight_domain_vulnerabilities_summary", description = "Vulnerabilities (CVEs) counted by criticity for a domain.")
    public String domainVulnerabilitiesSummary(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = BODY_FILTER, required = false) Map<String, Object> filter) {
        return c.post("/domains/{domainId}/vulnerabilities/aggregated", map("domainId", domainId), null, bodyOrEmpty(filter));
    }

    @Tool(name = "highlight_application_vulnerabilities_summary", description = "Vulnerabilities (CVEs) counted per application of a domain.")
    public String applicationsVulnerabilitiesSummary(@ToolParam(description = DOMAIN) Long domainId) {
        return c.post("/domains/{domainId}/applications/vulnerabilities/aggregated", map("domainId", domainId), null, Map.of());
    }

    @Tool(name = "highlight_domain_license_risk", description = "Open-source license risk (legal exposure) aggregated by criticity for a domain.")
    public String domainLicenseRisk(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = BODY_FILTER, required = false) Map<String, Object> filter) {
        return c.post("/domains/{domainId}/licenseRisk/aggregated", map("domainId", domainId), null, bodyOrEmpty(filter));
    }

    @Tool(name = "highlight_license_profiles", description = "License risk profiles of a domain (which licenses are accepted / risky).")
    public String licenseProfiles(@ToolParam(description = DOMAIN) Long domainId) {
        return c.get("/domains/{domainId}/licenses/profiles", map("domainId", domainId), null);
    }

    @Tool(name = "highlight_component_timeline", description = "Timeline (versions, licenses, CVEs) of one component, from its component ID.")
    public String componentTimeline(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = "Component ID") Long componentId) {
        return c.get("/domains/{domainId}/components/{componentId}/timeline", map("domainId", domainId, "componentId", componentId), null);
    }

    @Tool(name = "highlight_application_dependencies", description = "Dependency tree (third-party dependencies) of an application, paginated with start/max.")
    public String applicationDependencies(@ToolParam(description = APP) Long applicationId,
            @ToolParam(description = "Pagination offset", required = false) Integer start,
            @ToolParam(description = "Page size", required = false) Integer max) {
        return c.get("/resources/application/{applicationId}/dependencies", map("applicationId", applicationId),
                map("start", start, "max", max));
    }

    // ================================================================== Cloud readiness

    @Tool(name = "highlight_domain_cloud_requirements", description = "Cloud readiness: cloud patterns (blockers, boosters) detected across a domain.")
    public String domainCloudRequirements(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = FILTERS, required = false) Map<String, Object> filters) {
        return c.get("/cloud/requirements/{domainId}", map("domainId", domainId), filters);
    }

    @Tool(name = "highlight_domain_cloud_containerization", description = "Cloud readiness: containerization potential of the applications of a domain.")
    public String domainCloudContainerization(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = FILTERS, required = false) Map<String, Object> filters) {
        return c.get("/cloud/containerization/{domainId}", map("domainId", domainId), filters);
    }

    @Tool(name = "highlight_domain_cloud_data", description = "Cloud readiness: data-layer information (databases, data services) for a domain.")
    public String domainCloudData(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = FILTERS, required = false) Map<String, Object> filters) {
        return c.get("/cloud/data/{domainId}", map("domainId", domainId), filters);
    }

    @Tool(name = "highlight_domain_cloud_transferability", description = "Cloud readiness: transferability (lift & shift effort) for a domain.")
    public String domainCloudTransferability(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = FILTERS, required = false) Map<String, Object> filters) {
        return c.get("/cloud/transferability/{domainId}", map("domainId", domainId), filters);
    }

    @Tool(name = "highlight_domain_cloud_recommendations", description = "Cloud service recommendations (target platforms/services) for a domain; recommendationType optional.")
    public String domainCloudRecommendations(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = FILTERS + " plus optional recommendationType", required = false) Map<String, Object> filters) {
        return c.get("/domains/{domainId}/recommendation", map("domainId", domainId), filters);
    }

    @Tool(name = "highlight_application_cloud", description = "Cloud readiness of one application. aspect = recommendation | containerization | transferability.")
    public String applicationCloud(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = APP) Long applicationId,
            @ToolParam(description = "recommendation, containerization or transferability") String aspect,
            @ToolParam(description = "For aspect=recommendation only: recommendationType", required = false) String recommendationType) {
        String a = aspect == null ? "" : aspect.trim().toLowerCase();
        if (!a.equals("recommendation") && !a.equals("containerization") && !a.equals("transferability")) {
            return "{\"error\":true,\"message\":\"aspect must be recommendation, containerization or transferability\"}";
        }
        return c.get("/domains/{domainId}/applications/{applicationId}/" + a,
                map("domainId", domainId, "applicationId", applicationId), map("recommendationType", recommendationType));
    }

    // ================================================================== Green coding

    @Tool(name = "highlight_domain_green_data", description = "Green coding: energy / carbon estimation data for a domain. Optional estimator overrides (nserver, ts, emanufacturing, lifetime, ed, ci).")
    public String domainGreenData(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = FILTERS + " plus optional estimator parameters", required = false) Map<String, Object> filters) {
        return c.get("/green/data/{domainId}", map("domainId", domainId), filters);
    }

    @Tool(name = "highlight_domain_green_requirements", description = "Green coding: green patterns (inefficient practices) detected across a domain.")
    public String domainGreenRequirements(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = FILTERS, required = false) Map<String, Object> filters) {
        return c.get("/green/requirements/{domainId}", map("domainId", domainId), filters);
    }

    @Tool(name = "highlight_application_green", description = "Green coding data and estimator parameters of one application.")
    public String applicationGreen(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = APP) Long applicationId) {
        return c.get("/green/domains/{domainId}/applications/{applicationId}",
                map("domainId", domainId, "applicationId", applicationId), null);
    }

    // ================================================================== Agentic (AI) readiness

    @Tool(name = "highlight_domain_ai_opportunities", description = "Agentic / AI readiness: AI opportunities detected across a domain's applications.")
    public String domainAiOpportunities(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = FILTERS, required = false) Map<String, Object> filters) {
        return c.get("/aiStrategy/opportunity/domains/{domainId}", map("domainId", domainId), filters);
    }

    @Tool(name = "highlight_application_ai_opportunities", description = "Agentic / AI readiness: AI opportunities of one application.")
    public String applicationAiOpportunities(@ToolParam(description = DOMAIN) Long domainId,
            @ToolParam(description = APP) Long applicationId) {
        return c.get("/aiStrategy/opportunity/domains/{domainId}/applications/{applicationId}",
                map("domainId", domainId, "applicationId", applicationId), null);
    }

    // ================================================================== Reference data

    @Tool(name = "highlight_pattern_definitions", description = "Definitions of Highlight patterns (rules). kind = health | cloud | green | ai. Provide 'key' for a single pattern, otherwise all are listed.")
    public String patternDefinitions(@ToolParam(description = "health, cloud, green or ai") String kind,
            @ToolParam(description = "Optional pattern key", required = false) String key) {
        String base;
        switch (kind == null ? "" : kind.trim().toLowerCase()) {
            case "health" -> base = "/health/pattern";
            case "cloud" -> base = "/cloud/pattern";
            case "green" -> base = "/green/pattern";
            case "ai" -> base = "/aiStrategy/pattern";
            default -> {
                return "{\"error\":true,\"message\":\"kind must be health, cloud, green or ai\"}";
            }
        }
        if (key == null || key.isBlank()) {
            return c.get(base, Map.of(), null);
        }
        return c.get(base + "/{key}", map("key", key), null);
    }
}

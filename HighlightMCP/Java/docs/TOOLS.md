# MCP tools catalogue

The server publishes **47 curated tools** plus **3 generic tools** (50 in total). All curated tools are read-only and return the raw JSON of the Highlight REST API.

**Conventions**

* `domainId` — the Highlight domain (company or sub-domain) ID; `applicationId` — the application ID. Find them with `highlight_get_company`, `highlight_list_subdomains`, `highlight_list_applications`.
* `filters` / `filter` — optional object restricting the applications considered: `tagIds`, `technologyIds`, `campaignIds`, `segmentIds`, `domainIds`, `appClientRef` (query form) / `appClientRefs` (body form), `metricIds`, `hasResult` (`none|scan|survey|scanAndSurvey`), `applicationType` (`applicationGroup|applicationMember|applicationUngroup`).
* Arrays become repeated query parameters (`tagIds=1&tagIds=2`) as required by the API.
* Responses longer than `highlight.max-response-chars` are truncated with an explicit marker.

## Portfolio / organisation

| Tool | Purpose | Parameters (`?` = optional) |
|---|---|---|
| `highlight_get_domain` | Get a Highlight domain (company or sub-domain): name, hierarchy, settings. | `domainId` |
| `highlight_list_subdomains` | List the sub-domains (children) of a domain. Use expand=true style detail via the optional 'expand' flag. | `domainId`, `expand?` |
| `highlight_get_company` | Get company information (name, license, settings) from a company ID. | `companyId` |
| `highlight_list_applications` | List the applications of a domain (portfolio view) with their basic model. Supports filters by tag, technology, campaign, segment, client reference. | `domainId`, `filters?` |
| `highlight_get_application` | Get one application with its latest scores. Optional 'expand' adds detail (e.g. results). | `domainId`, `applicationId`, `options?` |
| `highlight_get_application_by_client_ref` | Get one application from its client reference (the external ID set at creation). | `domainId`, `clientRef`, `options?` |
| `highlight_list_application_results` | List the scan/survey results (snapshots over time) of an application. Use it to get resultIds and see trends. | `domainId`, `applicationId` |
| `highlight_get_application_result` | Get the detail of one application result (scores for software health, cloud, green, open-source, etc.). | `domainId`, `applicationId`, `resultId` |
| `highlight_get_application_snapshot` | Get the full snapshot (all indicators) of an application result. | `domainId`, `applicationId`, `applicationResultId` |
| `highlight_get_application_tags` | List the tags attached to an application. | `domainId`, `applicationId` |
| `highlight_get_application_segmentations` | Get the segmentation (business classification) values of an application. | `domainId`, `applicationId` |
| `highlight_list_domain_tags` | List the tags defined in a domain (filter by id, name or clientRef). | `domainId`, `options?` |
| `highlight_list_campaigns` | List the survey/assessment campaigns of a domain. | `domainId` |
| `highlight_list_segmentations` | List the segmentation group definitions of a domain, or the segment assignment of all applications when 'applications' is true. | `domainId`, `applications?`, `filters?` |
| `highlight_top_applications` | Rank applications of a domain for a portfolio decision. metric = investResources | refactor | immediateAttention | risingStars. | `domainId`, `metric`, `limit?`, `order?`, `filter?` |

## Software health, risks, maintenance

| Tool | Purpose | Parameters (`?` = optional) |
|---|---|---|
| `highlight_domain_top_alerts` | Top 20 risk alerts (code insights) across a domain, by software health factor. | `domainId`, `limit?` |
| `highlight_get_application_top_risks` | Top risks (code insights / alerts) of the latest result of an application. | `domainId`, `applicationId` |
| `highlight_domain_technical_debt` | Technical debt effort (person-days) aggregated by health factor for a domain; supports filters. | `domainId`, `filters?` |
| `highlight_application_technical_debt` | Technical debt effort (person-days) aggregated by health factor for one application. | `domainId`, `applicationId` |
| `highlight_domain_cwe_rules` | CWE weaknesses with the Highlight rules that detect them, aggregated for a domain (security view). | `domainId`, `filters?` |
| `highlight_domain_keywords` | Most frequent keywords/technologies found in the latest results of a domain. | `domainId`, `filters?` |
| `highlight_domain_goal_tracking` | Current goal tracking (KPI targets vs actuals) for a domain; set trend=true for the evolution over time. | `domainId`, `trend?`, `filters?` |
| `highlight_application_goal_tracking` | Goal tracking for one application; set trend=true for the evolution over time. | `domainId`, `applicationId`, `trend?` |
| `highlight_scan_processing_status` | Status of scan processing for a company: latest running summary, or the failed scans when 'failed' is true. | `companyId`, `failed?` |
| `highlight_benchmark` | Highlight benchmark metrics (industry reference values to compare scores), or benchmark alerts when alerts=true. | `alerts?` |

## Third-party / open source risk

| Tool | Purpose | Parameters (`?` = optional) |
|---|---|---|
| `highlight_application_third_parties` | Third-party components (open source and commercial) used by an application, with versions, licenses and CVEs. | `domainId`, `applicationId` |
| `highlight_domain_third_parties` | Third-party components used across a domain (catalog level). | `domainId` |
| `highlight_domain_components` | Components (name, version, license, vulnerabilities, status) used in a domain; supports filters and projectName. | `domainId`, `filters?` |
| `highlight_domain_vulnerabilities` | Known vulnerabilities (CVEs) found in third-party components of a domain. criticity filters the severity (e.g. critical, high). | `domainId`, `criticity?`, `filter?` |
| `highlight_domain_vulnerabilities_summary` | Vulnerabilities (CVEs) counted by criticity for a domain. | `domainId`, `filter?` |
| `highlight_application_vulnerabilities_summary` | Vulnerabilities (CVEs) counted per application of a domain. | `domainId` |
| `highlight_domain_license_risk` | Open-source license risk (legal exposure) aggregated by criticity for a domain. | `domainId`, `filter?` |
| `highlight_license_profiles` | License risk profiles of a domain (which licenses are accepted / risky). | `domainId` |
| `highlight_component_timeline` | Timeline (versions, licenses, CVEs) of one component, from its component ID. | `domainId`, `componentId` |
| `highlight_application_dependencies` | Dependency tree (third-party dependencies) of an application, paginated with start/max. | `applicationId`, `start?`, `max?` |

## Cloud readiness

| Tool | Purpose | Parameters (`?` = optional) |
|---|---|---|
| `highlight_domain_cloud_requirements` | Cloud readiness: cloud patterns (blockers, boosters) detected across a domain. | `domainId`, `filters?` |
| `highlight_domain_cloud_containerization` | Cloud readiness: containerization potential of the applications of a domain. | `domainId`, `filters?` |
| `highlight_domain_cloud_data` | Cloud readiness: data-layer information (databases, data services) for a domain. | `domainId`, `filters?` |
| `highlight_domain_cloud_transferability` | Cloud readiness: transferability (lift & shift effort) for a domain. | `domainId`, `filters?` |
| `highlight_domain_cloud_recommendations` | Cloud service recommendations (target platforms/services) for a domain; recommendationType optional. | `domainId`, `filters?` |
| `highlight_application_cloud` | Cloud readiness of one application. aspect = recommendation | containerization | transferability. | `domainId`, `applicationId`, `aspect`, `recommendationType?` |

## Green coding

| Tool | Purpose | Parameters (`?` = optional) |
|---|---|---|
| `highlight_domain_green_data` | Green coding: energy / carbon estimation data for a domain. Optional estimator overrides (nserver, ts, emanufacturing, lifetime, ed, ci). | `domainId`, `filters?` |
| `highlight_domain_green_requirements` | Green coding: green patterns (inefficient practices) detected across a domain. | `domainId`, `filters?` |
| `highlight_application_green` | Green coding data and estimator parameters of one application. | `domainId`, `applicationId` |

## Agentic (AI) readiness

| Tool | Purpose | Parameters (`?` = optional) |
|---|---|---|
| `highlight_domain_ai_opportunities` | Agentic / AI readiness: AI opportunities detected across a domain's applications. | `domainId`, `filters?` |
| `highlight_application_ai_opportunities` | Agentic / AI readiness: AI opportunities of one application. | `domainId`, `applicationId` |

## Reference data

| Tool | Purpose | Parameters (`?` = optional) |
|---|---|---|
| `highlight_pattern_definitions` | Definitions of Highlight patterns (rules). kind = health | cloud | green | ai. Provide 'key' for a single pattern, otherwise all are listed. | `kind`, `key?` |

## Generic API access (all 185 operations)

| Tool | Purpose |
|---|---|
| `highlight_search_api` | Search the live Swagger catalogue by keywords / tag / method. |
| `highlight_describe_api` | Parameters, enums and expanded request-body schema of one operation. |
| `highlight_call_api` | Execute a catalogued operation (`pathParams`, `query`, `body`). Non-GET calls are refused unless `highlight.allow-write=true`; DELETE needs `highlight.allow-delete=true`. |

Typical flow when no curated tool fits (e.g. *"list the surveys of domain 12"*):

1. `highlight_search_api {"query":"surveys","method":"GET"}` → finds `GET /domains/{domainId}/surveys`
2. `highlight_describe_api {"method":"GET","path":"/domains/{domainId}/surveys"}`
3. `highlight_call_api {"method":"GET","path":"/domains/{domainId}/surveys","pathParams":{"domainId":12}}`

## Example prompts

| Theme | Prompt |
|---|---|
| Portfolio | "List the applications of domain 1234 and group them by technology." |
| Technical debt | "Which 5 applications of domain 1234 should we refactor first, and what is their technical-debt effort per health factor?" |
| Software health | "Show the top risks of application 5678 and compare its scores with the benchmark." |
| Maintenance | "When was application 5678 last scanned, and did any scan fail recently for company 1234?" |
| Third-party risk | "Which critical CVEs affect domain 1234, in which components and applications? Any high-risk licenses?" |
| Cloud readiness | "How containerizable is application 5678, and which cloud services are recommended?" |
| Green coding | "Estimate the energy footprint of domain 1234 and list the green patterns to fix first." |
| Agentic readiness | "Which AI opportunities exist for application 5678?" |

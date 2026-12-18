package com.castsoftware.highlight.mcp.tools;

import java.io.IOException;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.Optional;

import org.springframework.ai.tool.annotation.Tool;
import org.springframework.ai.tool.annotation.ToolParam;
import org.springframework.stereotype.Component;

import com.castsoftware.highlight.mcp.client.ApiCatalog;
import com.castsoftware.highlight.mcp.client.ApiCatalog.Operation;
import com.castsoftware.highlight.mcp.client.HighlightClient;
import com.castsoftware.highlight.mcp.config.HighlightProperties;
import com.fasterxml.jackson.databind.ObjectMapper;

/**
 * Generic tools giving access to the full Highlight REST API (every operation of the Swagger document):
 * discover, describe, then call. Calls are validated against the catalog (no arbitrary URLs) and write
 * operations are refused unless explicitly enabled in the configuration.
 */
@Component
public class HighlightApiTools {

    private final ApiCatalog catalog;
    private final HighlightClient client;
    private final HighlightProperties props;
    private final ObjectMapper mapper = new ObjectMapper();

    public HighlightApiTools(ApiCatalog catalog, HighlightClient client, HighlightProperties props) {
        this.catalog = catalog;
        this.client = client;
        this.props = props;
    }

    @Tool(name = "highlight_search_api", description = "Search the complete Highlight REST API (180+ operations) by keywords, tag or HTTP method. "
            + "Use it when no dedicated highlight_* tool fits. Returns method, path, tags and summary; then use highlight_describe_api and highlight_call_api.")
    public String searchApi(
            @ToolParam(description = "Keywords, e.g. 'technical debt', 'license', 'survey'. Empty = list by tag/method", required = false) String query,
            @ToolParam(description = "Optional API tag, e.g. Applications, Domains, Green, Cloud, Components, Surveys, Tags", required = false) String tag,
            @ToolParam(description = "Optional HTTP method filter (GET, POST, PUT, PATCH, DELETE)", required = false) String method,
            @ToolParam(description = "Max results (default 25)", required = false) Integer limit) {
        try {
            catalog.ensureLoaded();
        } catch (IOException e) {
            return specError(e);
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
            return specError(e);
        }
        List<Operation> found = catalog.search(query, tag, method, limit == null ? 25 : limit);
        List<Map<String, Object>> out = found.stream().map(o -> {
            Map<String, Object> m = new LinkedHashMap<>();
            m.put("method", o.method());
            m.put("path", o.path());
            m.put("tags", o.tags());
            m.put("summary", o.summary());
            return m;
        }).toList();
        Map<String, Object> res = new LinkedHashMap<>();
        res.put("count", out.size());
        res.put("availableTags", catalog.tags());
        res.put("operations", out);
        return json(res);
    }

    @Tool(name = "highlight_describe_api", description = "Describe one Highlight REST operation: parameters (path/query/header), enums and the expanded request body schema.")
    public String describeApi(
            @ToolParam(description = "HTTP method, e.g. GET") String method,
            @ToolParam(description = "Path template exactly as returned by highlight_search_api, e.g. /domains/{domainId}/applications") String path) {
        try {
            catalog.ensureLoaded();
        } catch (IOException e) {
            return specError(e);
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
            return specError(e);
        }
        Optional<Operation> op = catalog.find(method, path);
        if (op.isEmpty()) {
            return "{\"error\":true,\"message\":\"Unknown operation. Use highlight_search_api to find valid method/path pairs.\"}";
        }
        return json(catalog.describe(op.get()));
    }

    @Tool(name = "highlight_call_api", description = "Call any Highlight REST operation found with highlight_search_api. Path variables go in pathParams, "
            + "query string in query (arrays are sent as repeated keys), JSON payload in body. Read-only (GET) unless the server administrator enabled writes.")
    public String callApi(
            @ToolParam(description = "HTTP method") String method,
            @ToolParam(description = "Path template, e.g. /domains/{domainId}/applications/{applicationId}/results") String path,
            @ToolParam(description = "Values for the {placeholders} of the path, e.g. {\"domainId\":123,\"applicationId\":456}", required = false) Map<String, Object> pathParams,
            @ToolParam(description = "Query parameters, e.g. {\"tagIds\":[1,2],\"limit\":10}", required = false) Map<String, Object> query,
            @ToolParam(description = "JSON request body for POST/PUT/PATCH operations", required = false) Map<String, Object> body) {
        try {
            catalog.ensureLoaded();
        } catch (IOException e) {
            return specError(e);
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
            return specError(e);
        }
        Optional<Operation> op = catalog.find(method, path);
        if (op.isEmpty()) {
            return "{\"error\":true,\"message\":\"Unknown operation: only method/path pairs listed by highlight_search_api are allowed.\"}";
        }
        Operation o = op.get();
        if (o.isWrite() && !props.isAllowWrite()) {
            return "{\"error\":true,\"message\":\"Write operations are disabled on this MCP server (highlight.allow-write=false). Only GET operations can be called.\"}";
        }
        if ("DELETE".equals(o.method()) && !props.isAllowDelete()) {
            return "{\"error\":true,\"message\":\"DELETE operations are disabled on this MCP server (highlight.allow-delete=false).\"}";
        }
        Object payload = o.isWrite() ? (body == null ? Map.of() : body) : null;
        return client.execute(o.method(), o.path(), pathParams, query, payload);
    }

    private String specError(Exception e) {
        return json(Map.of("error", true,
                "message", "Cannot load the Highlight API specification (" + e.getMessage()
                        + "). Check highlight.spec-url / highlight.spec-file. The dedicated highlight_* tools still work."));
    }

    private String json(Object o) {
        try {
            return mapper.writeValueAsString(o);
        } catch (IOException e) {
            return "{\"error\":true,\"message\":\"serialization failure\"}";
        }
    }
}

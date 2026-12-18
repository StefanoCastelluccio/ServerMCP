package com.castsoftware.highlight.mcp.client;

import java.io.IOException;
import java.net.InetSocketAddress;
import java.net.ProxySelector;
import java.net.URI;
import java.net.URLEncoder;
import java.net.http.HttpClient;
import java.net.http.HttpRequest;
import java.net.http.HttpResponse;
import java.nio.charset.StandardCharsets;
import java.time.Duration;
import java.util.Base64;
import java.util.Collection;
import java.util.Map;
import java.util.regex.Pattern;

import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

import com.castsoftware.highlight.mcp.config.HighlightProperties;
import com.fasterxml.jackson.databind.ObjectMapper;

/**
 * Thin HTTP client over the Highlight REST API. It never throws to callers: failures are returned as a
 * small JSON document ({"error":true,"status":..,"message":..}) so that the LLM can read and react to them.
 */
@Component
public class HighlightClient {

    private static final Logger log = LoggerFactory.getLogger(HighlightClient.class);
    private static final String DOMAIN_PLACEHOLDER = "{domain}";
    private static final Pattern DOMAIN_VALUE = Pattern.compile("[A-Za-z0-9]([A-Za-z0-9-]{0,61}[A-Za-z0-9])?");

    private final HighlightProperties props;
    private final ObjectMapper mapper = new ObjectMapper();
    private final HttpClient http;

    public HighlightClient(HighlightProperties props) {
        this.props = props;
        HttpClient.Builder b = HttpClient.newBuilder()
                .connectTimeout(Duration.ofSeconds(props.getConnectTimeoutSeconds()))
                .followRedirects(HttpClient.Redirect.NORMAL);
        if (props.getProxyHost() != null && !props.getProxyHost().isBlank() && props.getProxyPort() > 0) {
            b.proxy(ProxySelector.of(new InetSocketAddress(props.getProxyHost(), props.getProxyPort())));
        }
        this.http = b.build();
    }

    // ------------------------------------------------------------------ public API

    public String get(String template, Map<String, ?> pathVars, Map<String, ?> query) {
        return execute("GET", template, pathVars, query, null);
    }

    public String post(String template, Map<String, ?> pathVars, Map<String, ?> query, Object body) {
        return execute("POST", template, pathVars, query, body == null ? Map.of() : body);
    }

    /** Executes any method; returns the (possibly truncated) body or an error document. */
    public String execute(String method, String template, Map<String, ?> pathVars, Map<String, ?> query, Object body) {
        try {
            URI uri = URI.create(resolveBaseUrl(props.getBaseUrl(), DomainContext.get()) + expand(template, pathVars) + toQueryString(query));
            HttpRequest.Builder rb = HttpRequest.newBuilder(uri)
                    .timeout(Duration.ofSeconds(props.getRequestTimeoutSeconds()))
                    .header("Accept", "application/json");
            String auth = authorizationHeader();
            if (auth != null) {
                rb.header("Authorization", auth);
            }
            if (body != null) {
                rb.header("Content-Type", "application/json");
                rb.method(method, HttpRequest.BodyPublishers.ofString(mapper.writeValueAsString(body)));
            } else if ("GET".equals(method)) {
                rb.GET();
            } else {
                rb.method(method, HttpRequest.BodyPublishers.noBody());
            }
            log.debug("Highlight call: {} {}", method, uri);
            HttpResponse<String> resp = http.send(rb.build(), HttpResponse.BodyHandlers.ofString(StandardCharsets.UTF_8));
            if (resp.statusCode() >= 200 && resp.statusCode() < 300) {
                String text = resp.body() == null || resp.body().isBlank() ? "{\"status\":" + resp.statusCode() + "}" : resp.body();
                return truncate(text);
            }
            return error(resp.statusCode(), hint(resp.statusCode()) + " " + abbreviate(resp.body(), 1500));
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
            return error(-1, "Interrupted");
        } catch (IOException | IllegalArgumentException e) {
            log.warn("Highlight call failed: {} {} -> {}", method, template, e.toString());
            return error(-1, e.getClass().getSimpleName() + ": " + e.getMessage());
        }
    }

    /** Raw GET used for non-API documents (the Swagger spec). */
    public String fetchPlain(String url) throws IOException, InterruptedException {
        HttpRequest rq = HttpRequest.newBuilder(URI.create(url))
                .timeout(Duration.ofSeconds(props.getRequestTimeoutSeconds()))
                .header("Accept", "application/json").GET().build();
        HttpResponse<String> resp = http.send(rq, HttpResponse.BodyHandlers.ofString(StandardCharsets.UTF_8));
        if (resp.statusCode() != 200) {
            throw new IOException("HTTP " + resp.statusCode() + " while fetching " + url);
        }
        return resp.body();
    }

    // ------------------------------------------------------------------ helpers (package-visible for tests)

    /**
     * Expands the optional {domain} placeholder of the base URL with the value of the "domain" request header.
     * The value must be a single DNS label, so that it cannot redirect the call to another host or path.
     */
    static String resolveBaseUrl(String baseUrl, String domain) {
        String url = trimTrailingSlash(baseUrl);
        if (!url.contains(DOMAIN_PLACEHOLDER)) {
            return url;
        }
        if (domain == null || domain.isBlank()) {
            throw new IllegalArgumentException("highlight.base-url contains " + DOMAIN_PLACEHOLDER + " but the MCP request has no '"
                    + DomainContext.HEADER + "' HTTP header. Configure the MCP client to send the header \"" + DomainContext.HEADER
                    + ": <your-highlight-domain>\".");
        }
        if (!DOMAIN_VALUE.matcher(domain).matches()) {
            throw new IllegalArgumentException("Invalid '" + DomainContext.HEADER
                    + "' header value: only letters, digits and hyphens are allowed (max 63 characters).");
        }
        return url.replace(DOMAIN_PLACEHOLDER, domain);
    }

    /** Replaces {name} placeholders by URL-encoded values. */
    static String expand(String template, Map<String, ?> vars) {
        String out = template;
        if (vars != null) {
            for (Map.Entry<String, ?> e : vars.entrySet()) {
                out = out.replace("{" + e.getKey() + "}", encode(String.valueOf(e.getValue())));
            }
        }
        if (out.contains("{")) {
            throw new IllegalArgumentException("Unresolved path parameter in " + out);
        }
        return out;
    }

    /** Builds "?a=1&a=2&b=x"; collections are sent as repeated keys (swagger collectionFormat=multi). */
    static String toQueryString(Map<String, ?> query) {
        if (query == null || query.isEmpty()) {
            return "";
        }
        StringBuilder sb = new StringBuilder();
        for (Map.Entry<String, ?> e : query.entrySet()) {
            Object v = e.getValue();
            if (v == null) {
                continue;
            }
            if (v instanceof Collection<?> c) {
                for (Object o : c) {
                    append(sb, e.getKey(), o);
                }
            } else if (v instanceof Object[] arr) {
                for (Object o : arr) {
                    append(sb, e.getKey(), o);
                }
            } else {
                append(sb, e.getKey(), v);
            }
        }
        return sb.length() == 0 ? "" : "?" + sb;
    }

    private static void append(StringBuilder sb, String key, Object value) {
        if (value == null) {
            return;
        }
        if (sb.length() > 0) {
            sb.append('&');
        }
        sb.append(encode(key)).append('=').append(encode(String.valueOf(value)));
    }

    static String encode(String s) {
        return URLEncoder.encode(s, StandardCharsets.UTF_8).replace("+", "%20");
    }

    private String authorizationHeader() {
        if (props.getToken() != null && !props.getToken().isBlank()) {
            return "Bearer " + props.getToken().trim();
        }
        if (props.getUsername() != null && !props.getUsername().isBlank()) {
            String raw = props.getUsername() + ":" + (props.getPassword() == null ? "" : props.getPassword());
            return "Basic " + Base64.getEncoder().encodeToString(raw.getBytes(StandardCharsets.UTF_8));
        }
        return null;
    }

    private String truncate(String text) {
        int max = props.getMaxResponseChars();
        if (max > 0 && text.length() > max) {
            return text.substring(0, max) + "\n\n[TRUNCATED: response was " + text.length()
                    + " characters, showing the first " + max
                    + ". Narrow the request with filters (tagIds, technologyIds, campaignIds, ...) or a more specific tool.]";
        }
        return text;
    }

    private static String hint(int status) {
        return switch (status) {
            case 401 -> "Unauthorized: check highlight.token (or username/password) of the MCP server.";
            case 403 -> "Forbidden: the Highlight user lacks permission for this resource.";
            case 404 -> "Not found: check the domainId / applicationId / path.";
            default -> "";
        };
    }

    private static String abbreviate(String s, int max) {
        if (s == null) {
            return "";
        }
        return s.length() <= max ? s : s.substring(0, max) + "...";
    }

    private String error(int status, String message) {
        try {
            return mapper.writeValueAsString(Map.of("error", true, "status", status, "message", message.trim()));
        } catch (IOException e) {
            return "{\"error\":true,\"status\":" + status + "}";
        }
    }

    private static String trimTrailingSlash(String s) {
        return s.endsWith("/") ? s.substring(0, s.length() - 1) : s;
    }
}

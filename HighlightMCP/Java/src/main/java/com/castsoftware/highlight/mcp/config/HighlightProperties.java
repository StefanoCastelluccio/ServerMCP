package com.castsoftware.highlight.mcp.config;

import java.util.List;

import org.springframework.boot.context.properties.ConfigurationProperties;

/**
 * Configuration bound from the {@code highlight.*} properties (application.yml, environment, CLI).
 */
@ConfigurationProperties(prefix = "highlight")
public class HighlightProperties {

    /**
     * Base URL of the Highlight REST API (without trailing slash). It may contain a {domain} placeholder, replaced
     * at each call with the value of the "domain" HTTP header sent by the MCP client.
     */
    private String baseUrl = "https://rpa.casthighlight.com/WS2";

    /** URL of the Swagger / OpenAPI document, used by the generic API discovery tools. */
    private String specUrl = "https://rpa.casthighlight.com/api-doc/swagger.json";

    /** Optional local copy of swagger.json (used instead of specUrl when set; useful for air-gapped hosts). */
    private String specFile = "";

    /** Highlight user token (preferred). Sent as "Authorization: Bearer ...". */
    private String token = "";

    /** Highlight login (e-mail) for Basic authentication, used only when no token is set. */
    private String username = "";

    /** Highlight password for Basic authentication. */
    private String password = "";

    /** Allow write operations (POST/PUT/PATCH) through the generic highlight_call_api tool. */
    private boolean allowWrite = false;

    /** Allow DELETE operations through the generic highlight_call_api tool (requires allowWrite too). */
    private boolean allowDelete = false;

    /** Maximum number of characters returned by a tool before the answer is truncated. */
    private int maxResponseChars = 60000;

    /** HTTP connect timeout in seconds. */
    private int connectTimeoutSeconds = 15;

    /** HTTP request timeout in seconds. */
    private int requestTimeoutSeconds = 120;

    /** Optional outbound HTTP proxy. */
    private String proxyHost = "";
    private int proxyPort = 0;

    private final Security security = new Security();

    public static class Security {
        /** If set, every call to the MCP endpoint must carry this key (Authorization: Bearer or X-API-Key). */
        private String apiKey = "";

        /** Extra browser origins accepted on the MCP endpoint (localhost origins are always accepted). */
        private List<String> allowedOrigins = List.of();

        public String getApiKey() { return apiKey; }
        public void setApiKey(String apiKey) { this.apiKey = apiKey; }
        public List<String> getAllowedOrigins() { return allowedOrigins; }
        public void setAllowedOrigins(List<String> allowedOrigins) { this.allowedOrigins = allowedOrigins; }
    }

    public String getBaseUrl() { return baseUrl; }
    public void setBaseUrl(String baseUrl) { this.baseUrl = baseUrl; }
    public String getSpecUrl() { return specUrl; }
    public void setSpecUrl(String specUrl) { this.specUrl = specUrl; }
    public String getSpecFile() { return specFile; }
    public void setSpecFile(String specFile) { this.specFile = specFile; }
    public String getToken() { return token; }
    public void setToken(String token) { this.token = token; }
    public String getUsername() { return username; }
    public void setUsername(String username) { this.username = username; }
    public String getPassword() { return password; }
    public void setPassword(String password) { this.password = password; }
    public boolean isAllowWrite() { return allowWrite; }
    public void setAllowWrite(boolean allowWrite) { this.allowWrite = allowWrite; }
    public boolean isAllowDelete() { return allowDelete; }
    public void setAllowDelete(boolean allowDelete) { this.allowDelete = allowDelete; }
    public int getMaxResponseChars() { return maxResponseChars; }
    public void setMaxResponseChars(int maxResponseChars) { this.maxResponseChars = maxResponseChars; }
    public int getConnectTimeoutSeconds() { return connectTimeoutSeconds; }
    public void setConnectTimeoutSeconds(int v) { this.connectTimeoutSeconds = v; }
    public int getRequestTimeoutSeconds() { return requestTimeoutSeconds; }
    public void setRequestTimeoutSeconds(int v) { this.requestTimeoutSeconds = v; }
    public String getProxyHost() { return proxyHost; }
    public void setProxyHost(String proxyHost) { this.proxyHost = proxyHost; }
    public int getProxyPort() { return proxyPort; }
    public void setProxyPort(int proxyPort) { this.proxyPort = proxyPort; }
    public Security getSecurity() { return security; }
}

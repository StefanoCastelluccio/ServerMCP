package com.castsoftware.highlight.mcp.client;

/**
 * Carries the value of the {@code domain} HTTP header of the current MCP request down to {@link HighlightClient},
 * which uses it to expand the {@code {domain}} placeholder of {@code highlight.base-url}.
 */
public final class DomainContext {

    /** Name of the HTTP header sent by the MCP client (case-insensitive). */
    public static final String HEADER = "domain";

    /** Key under which the header value travels in the MCP transport context. */
    public static final String CONTEXT_KEY = "highlight.domain";

    private static final ThreadLocal<String> CURRENT = new ThreadLocal<>();

    private DomainContext() {
    }

    public static void set(String domain) {
        if (domain == null || domain.isBlank()) {
            CURRENT.remove();
        } else {
            CURRENT.set(domain.trim());
        }
    }

    public static String get() {
        return CURRENT.get();
    }

    public static void clear() {
        CURRENT.remove();
    }
}

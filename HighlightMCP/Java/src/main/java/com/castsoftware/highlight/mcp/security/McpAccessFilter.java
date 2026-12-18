package com.castsoftware.highlight.mcp.security;

import java.io.IOException;
import java.net.URI;
import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;
import java.util.Locale;

import org.springframework.core.Ordered;
import org.springframework.core.annotation.Order;
import org.springframework.stereotype.Component;
import org.springframework.web.filter.OncePerRequestFilter;

import com.castsoftware.highlight.mcp.config.HighlightProperties;

import jakarta.servlet.FilterChain;
import jakarta.servlet.ServletException;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;

/**
 * Protects the MCP endpoint:
 * <ul>
 *   <li>optional shared API key ({@code highlight.security.api-key}) via "Authorization: Bearer" or "X-API-Key";</li>
 *   <li>Origin validation (DNS-rebinding protection mandated by the MCP specification): browser origins must be
 *       localhost or listed in {@code highlight.security.allowed-origins}. Non-browser clients send no Origin.</li>
 * </ul>
 * The health endpoint stays open so that monitoring works.
 */
@Component
@Order(Ordered.HIGHEST_PRECEDENCE + 10)
public class McpAccessFilter extends OncePerRequestFilter {

    private final HighlightProperties props;

    public McpAccessFilter(HighlightProperties props) {
        this.props = props;
    }

    @Override
    protected boolean shouldNotFilter(HttpServletRequest request) {
        return request.getRequestURI().startsWith("/actuator/health");
    }

    @Override
    protected void doFilterInternal(HttpServletRequest req, HttpServletResponse res, FilterChain chain)
            throws ServletException, IOException {
        String origin = req.getHeader("Origin");
        if (origin != null && !originAllowed(origin)) {
            res.sendError(HttpServletResponse.SC_FORBIDDEN, "Origin not allowed");
            return;
        }
        String expected = props.getSecurity().getApiKey();
        if (expected != null && !expected.isBlank() && !keyMatches(req, expected)) {
            res.setHeader("WWW-Authenticate", "Bearer realm=\"highlight-mcp\"");
            res.sendError(HttpServletResponse.SC_UNAUTHORIZED, "Missing or invalid API key");
            return;
        }
        chain.doFilter(req, res);
    }

    private static boolean keyMatches(HttpServletRequest req, String expected) {
        String presented = req.getHeader("X-API-Key");
        if (presented == null) {
            String auth = req.getHeader("Authorization");
            if (auth != null && auth.regionMatches(true, 0, "Bearer ", 0, 7)) {
                presented = auth.substring(7).trim();
            }
        }
        return presented != null && MessageDigest.isEqual(
                presented.getBytes(StandardCharsets.UTF_8), expected.getBytes(StandardCharsets.UTF_8));
    }

    private boolean originAllowed(String origin) {
        try {
            String host = URI.create(origin).getHost();
            if (host != null) {
                String h = host.toLowerCase(Locale.ROOT);
                if (h.equals("localhost") || h.equals("127.0.0.1") || h.equals("[::1]") || h.equals("::1")) {
                    return true;
                }
            }
        } catch (IllegalArgumentException e) {
            return false;
        }
        return props.getSecurity().getAllowedOrigins().stream().anyMatch(a -> a.equalsIgnoreCase(origin));
    }
}

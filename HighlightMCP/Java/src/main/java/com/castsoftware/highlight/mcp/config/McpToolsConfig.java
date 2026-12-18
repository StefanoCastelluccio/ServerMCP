package com.castsoftware.highlight.mcp.config;

import java.util.Arrays;
import java.util.Map;

import org.springframework.ai.mcp.server.common.autoconfigure.properties.McpServerStreamableHttpProperties;
import org.springframework.ai.tool.ToolCallback;
import org.springframework.ai.tool.ToolCallbackProvider;
import org.springframework.ai.tool.method.MethodToolCallbackProvider;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

import com.castsoftware.highlight.mcp.client.DomainContext;
import com.castsoftware.highlight.mcp.tools.HighlightApiTools;
import com.castsoftware.highlight.mcp.tools.HighlightTools;
import com.fasterxml.jackson.databind.ObjectMapper;

import io.modelcontextprotocol.common.McpTransportContext;
import io.modelcontextprotocol.json.jackson.JacksonMcpJsonMapper;
import io.modelcontextprotocol.server.transport.WebMvcStreamableServerTransportProvider;

/** Registers the @Tool methods with the Spring AI MCP server auto-configuration. */
@Configuration
public class McpToolsConfig {

    @Bean
    public ToolCallbackProvider highlightToolCallbackProvider(HighlightTools tools, HighlightApiTools apiTools) {
        ToolCallback[] callbacks = MethodToolCallbackProvider.builder().toolObjects(tools, apiTools).build().getToolCallbacks();
        return ToolCallbackProvider.from(Arrays.stream(callbacks).map(DomainScopedToolCallback::new).toList());
    }

    /**
     * Same transport as the Spring AI auto-configuration, plus an extractor that copies the {@code domain} HTTP header
     * into the MCP transport context (the auto-configured one discards all headers).
     */
    @Bean
    public WebMvcStreamableServerTransportProvider webMvcStreamableServerTransportProvider(
            ObjectMapper objectMapper, McpServerStreamableHttpProperties properties) {
        return WebMvcStreamableServerTransportProvider.builder()
                .jsonMapper(new JacksonMcpJsonMapper(objectMapper))
                .mcpEndpoint(properties.getMcpEndpoint())
                .keepAliveInterval(properties.getKeepAliveInterval())
                .disallowDelete(properties.isDisallowDelete())
                .contextExtractor(request -> {
                    String domain = request.headers().firstHeader(DomainContext.HEADER);
                    return domain == null || domain.isBlank()
                            ? McpTransportContext.EMPTY
                            : McpTransportContext.create(Map.of(DomainContext.CONTEXT_KEY, domain.trim()));
                })
                .build();
    }
}

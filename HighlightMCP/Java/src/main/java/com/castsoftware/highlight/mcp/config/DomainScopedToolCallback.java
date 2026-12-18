package com.castsoftware.highlight.mcp.config;

import org.springframework.ai.chat.model.ToolContext;
import org.springframework.ai.mcp.McpToolUtils;
import org.springframework.ai.tool.ToolCallback;
import org.springframework.ai.tool.definition.ToolDefinition;
import org.springframework.ai.tool.metadata.ToolMetadata;

import com.castsoftware.highlight.mcp.client.DomainContext;

/** Makes the {@code domain} header of the MCP request available to the wrapped tool for the duration of the call. */
class DomainScopedToolCallback implements ToolCallback {

    private final ToolCallback delegate;

    DomainScopedToolCallback(ToolCallback delegate) {
        this.delegate = delegate;
    }

    @Override
    public ToolDefinition getToolDefinition() {
        return delegate.getToolDefinition();
    }

    @Override
    public ToolMetadata getToolMetadata() {
        return delegate.getToolMetadata();
    }

    @Override
    public String call(String toolInput) {
        return delegate.call(toolInput);
    }

    @Override
    public String call(String toolInput, ToolContext toolContext) {
        DomainContext.set(domainOf(toolContext));
        try {
            return delegate.call(toolInput, toolContext);
        } finally {
            DomainContext.clear();
        }
    }

    private static String domainOf(ToolContext toolContext) {
        if (toolContext == null) {
            return null;
        }
        return McpToolUtils.getMcpExchange(toolContext)
                .map(ex -> ex.transportContext().get(DomainContext.CONTEXT_KEY))
                .map(Object::toString)
                .orElse(null);
    }
}

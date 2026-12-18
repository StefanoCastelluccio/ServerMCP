package com.castsoftware.highlight.mcp;

import org.springframework.boot.SpringApplication;
import org.springframework.boot.autoconfigure.SpringBootApplication;
import org.springframework.boot.context.properties.ConfigurationPropertiesScan;

/**
 * Entry point of the CAST Highlight MCP server.
 * Exposes the Highlight REST API as Model Context Protocol tools over streamable HTTP.
 */
@SpringBootApplication
@ConfigurationPropertiesScan
public class HighlightMcpApplication {

    public static void main(String[] args) {
        SpringApplication.run(HighlightMcpApplication.class, args);
    }
}

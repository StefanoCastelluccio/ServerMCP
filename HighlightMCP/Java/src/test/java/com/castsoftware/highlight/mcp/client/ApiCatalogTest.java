package com.castsoftware.highlight.mcp.client;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertTrue;

import org.junit.jupiter.api.Test;

import com.castsoftware.highlight.mcp.config.HighlightProperties;

class ApiCatalogTest {

    private static final String SPEC = """
            {"swagger":"2.0","paths":{
              "/domains/{domainId}/applications":{
                "get":{"tags":["Applications"],"summary":"Get all applications","operationId":"list",
                  "parameters":[{"name":"domainId","in":"path","required":true,"type":"integer"},
                                {"name":"tagIds","in":"query","type":"array","items":{"type":"integer"}}]},
                "post":{"tags":["Applications"],"summary":"Create or update applications",
                  "parameters":[{"name":"body","in":"body","required":true,"schema":{"$ref":"#/definitions/App"}}]}},
              "/benchmark":{"get":{"tags":["Benchmark"],"summary":"Get benchmark metrics"}}},
             "definitions":{"App":{"type":"object","properties":{"name":{"type":"string"},"tags":{"type":"array","items":{"type":"string"}}}}}}
            """;

    private ApiCatalog catalog() throws Exception {
        HighlightProperties p = new HighlightProperties();
        ApiCatalog c = new ApiCatalog(p, new HighlightClient(p));
        c.load(SPEC);
        return c;
    }

    @Test
    void searchFindsByKeywordAndFiltersByMethod() throws Exception {
        ApiCatalog c = catalog();
        assertEquals(2, c.search("applications", null, null, 10).size());
        assertEquals(1, c.search("applications", null, "post", 10).size());
        assertEquals("/benchmark", c.search("benchmark", null, null, 10).get(0).path());
    }

    @Test
    void describeExpandsBodySchema() throws Exception {
        ApiCatalog c = catalog();
        var op = c.find("POST", "/domains/{domainId}/applications").orElseThrow();
        assertTrue(op.isWrite());
        assertTrue(c.describe(op).get("requestBody").toString().contains("name=string"));
    }

    @Test
    void unknownOperationIsNotFound() throws Exception {
        assertTrue(catalog().find("GET", "/nope").isEmpty());
    }
}

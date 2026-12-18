package com.castsoftware.highlight.mcp.client;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertThrows;

import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

import org.junit.jupiter.api.Test;

class HighlightClientTest {

    @Test
    void expandsAndEncodesPathVariables() {
        assertEquals("/domains/12/applications/a%20b",
                HighlightClient.expand("/domains/{domainId}/applications/{ref}", Map.of("domainId", 12, "ref", "a b")));
    }

    @Test
    void rejectsUnresolvedPlaceholders() {
        assertThrows(IllegalArgumentException.class, () -> HighlightClient.expand("/domains/{domainId}", Map.of()));
    }

    @Test
    void arraysAreSentAsRepeatedKeys() {
        Map<String, Object> q = new LinkedHashMap<>();
        q.put("tagIds", List.of(1, 2));
        q.put("hasResult", "scan");
        q.put("skipped", null);
        assertEquals("?tagIds=1&tagIds=2&hasResult=scan", HighlightClient.toQueryString(q));
    }

    @Test
    void baseUrlWithoutPlaceholderIsUnchanged() {
        assertEquals("https://rpa.casthighlight.com/WS2",
                HighlightClient.resolveBaseUrl("https://rpa.casthighlight.com/WS2/", "acme"));
    }

    @Test
    void domainPlaceholderIsExpanded() {
        assertEquals("https://acme.casthighlight.com/WS2",
                HighlightClient.resolveBaseUrl("https://{domain}.casthighlight.com/WS2", "acme"));
    }

    @Test
    void missingDomainIsRejected() {
        assertThrows(IllegalArgumentException.class,
                () -> HighlightClient.resolveBaseUrl("https://{domain}.casthighlight.com/WS2", null));
        assertThrows(IllegalArgumentException.class,
                () -> HighlightClient.resolveBaseUrl("https://{domain}.casthighlight.com/WS2", " "));
    }

    @Test
    void domainCannotChangeHostOrPath() {
        for (String bad : new String[] {"evil.com/x", "a@b", "a:8080", "a b", "-a", "a.b", "a/../b"}) {
            assertThrows(IllegalArgumentException.class,
                    () -> HighlightClient.resolveBaseUrl("https://{domain}.casthighlight.com/WS2", bad), bad);
        }
    }

    @Test
    void emptyQueryGivesEmptyString() {
        assertEquals("", HighlightClient.toQueryString(Map.of()));
        assertEquals("", HighlightClient.toQueryString(null));
    }
}

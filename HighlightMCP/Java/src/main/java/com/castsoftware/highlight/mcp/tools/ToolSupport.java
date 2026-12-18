package com.castsoftware.highlight.mcp.tools;

import java.util.LinkedHashMap;
import java.util.Map;

/** Small helpers shared by the tool classes. */
final class ToolSupport {

    private ToolSupport() {
    }

    /** Builds an ordered map from alternating key/value arguments; null values are skipped. */
    static Map<String, Object> map(Object... kv) {
        Map<String, Object> m = new LinkedHashMap<>();
        for (int i = 0; i + 1 < kv.length; i += 2) {
            if (kv[i + 1] != null) {
                m.put(String.valueOf(kv[i]), kv[i + 1]);
            }
        }
        return m;
    }

    /** Merges optional filters (may be null) with extra explicit query parameters. */
    static Map<String, Object> merge(Map<String, Object> filters, Object... kv) {
        Map<String, Object> m = new LinkedHashMap<>();
        if (filters != null) {
            m.putAll(filters);
        }
        m.putAll(map(kv));
        return m;
    }

    static Map<String, Object> bodyOrEmpty(Map<String, Object> filter) {
        return filter == null ? new LinkedHashMap<>() : filter;
    }
}

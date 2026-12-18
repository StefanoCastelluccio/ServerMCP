package com.castsoftware.highlight.mcp.client;

import java.io.IOException;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Locale;
import java.util.Map;
import java.util.Optional;

import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

import com.castsoftware.highlight.mcp.config.HighlightProperties;
import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;

/**
 * In-memory catalog of the Highlight REST operations, built from the Swagger 2.0 document. It powers the
 * generic discovery tools so that the 180+ endpoints are reachable without declaring 180 MCP tools.
 */
@Component
public class ApiCatalog {

    private static final Logger log = LoggerFactory.getLogger(ApiCatalog.class);
    private static final List<String> METHODS = List.of("get", "post", "put", "patch", "delete");

    /** One API operation. */
    public record Operation(String method, String path, String operationId, List<String> tags,
                            String summary, String description, List<Param> params, JsonNode bodySchema) {
        public boolean isWrite() {
            return !"GET".equals(method);
        }
    }

    /** One operation parameter. */
    public record Param(String name, String in, boolean required, String type, String description, List<String> enumValues) {
    }

    private final HighlightProperties props;
    private final HighlightClient client;
    private final ObjectMapper mapper = new ObjectMapper();

    private volatile JsonNode root;
    private volatile List<Operation> operations = List.of();

    public ApiCatalog(HighlightProperties props, HighlightClient client) {
        this.props = props;
        this.client = client;
    }

    // ------------------------------------------------------------------ loading

    /** Loads (once) the specification; throws IOException if it cannot be obtained. */
    public synchronized void ensureLoaded() throws IOException, InterruptedException {
        if (!operations.isEmpty()) {
            return;
        }
        String json;
        if (props.getSpecFile() != null && !props.getSpecFile().isBlank()) {
            json = Files.readString(Path.of(props.getSpecFile()));
        } else {
            json = client.fetchPlain(props.getSpecUrl());
        }
        load(json);
        log.info("Highlight API catalog loaded: {} operations", operations.size());
    }

    void load(String json) throws IOException {
        JsonNode spec = mapper.readTree(json);
        List<Operation> ops = new ArrayList<>();
        JsonNode paths = spec.path("paths");
        paths.fieldNames().forEachRemaining(p -> {
            JsonNode item = paths.get(p);
            for (String m : METHODS) {
                JsonNode op = item.get(m);
                if (op == null) {
                    continue;
                }
                List<String> tags = new ArrayList<>();
                op.path("tags").forEach(t -> tags.add(t.asText()));
                List<Param> params = new ArrayList<>();
                JsonNode bodySchema = null;
                for (JsonNode prm : op.path("parameters")) {
                    List<String> en = new ArrayList<>();
                    prm.path("enum").forEach(e -> en.add(e.asText()));
                    String in = prm.path("in").asText();
                    String type = prm.path("type").asText(prm.path("schema").has("$ref") ? "object" : "");
                    if (prm.has("items") && prm.path("items").has("type")) {
                        type = type + "<" + prm.path("items").path("type").asText() + ">";
                    }
                    params.add(new Param(prm.path("name").asText(), in, prm.path("required").asBoolean(false),
                            type, prm.path("description").asText(""), en));
                    if ("body".equals(in)) {
                        bodySchema = prm.path("schema");
                    }
                }
                ops.add(new Operation(m.toUpperCase(Locale.ROOT), p, op.path("operationId").asText(""), tags,
                        op.path("summary").asText(""), op.path("description").asText(""), params, bodySchema));
            }
        });
        this.root = spec;
        this.operations = List.copyOf(ops);
    }

    // ------------------------------------------------------------------ queries

    public List<String> tags() {
        return operations.stream().flatMap(o -> o.tags().stream()).distinct().sorted().toList();
    }

    public Optional<Operation> find(String method, String path) {
        String m = method == null ? "" : method.toUpperCase(Locale.ROOT);
        return operations.stream().filter(o -> o.method().equals(m) && o.path().equals(path)).findFirst();
    }

    public List<Operation> search(String query, String tag, String method, int limit) {
        String[] words = query == null || query.isBlank() ? new String[0] : query.toLowerCase(Locale.ROOT).split("\\s+");
        String m = method == null ? "" : method.toUpperCase(Locale.ROOT);
        record Scored(Operation op, int score) { }
        List<Scored> out = new ArrayList<>();
        for (Operation o : operations) {
            if (!m.isBlank() && !o.method().equals(m)) {
                continue;
            }
            if (tag != null && !tag.isBlank() && o.tags().stream().noneMatch(t -> t.equalsIgnoreCase(tag.trim()))) {
                continue;
            }
            String hay = (o.path() + " " + o.summary() + " " + String.join(" ", o.tags()) + " " + o.operationId())
                    .toLowerCase(Locale.ROOT);
            int score = 0;
            for (String w : words) {
                if (hay.contains(w)) {
                    score += o.path().toLowerCase(Locale.ROOT).contains(w) ? 3 : 1;
                } else {
                    score = -1000;
                    break;
                }
            }
            if (score >= 0) {
                out.add(new Scored(o, score));
            }
        }
        out.sort((a, b) -> Integer.compare(b.score(), a.score()));
        return out.stream().limit(Math.max(1, limit)).map(Scored::op).toList();
    }

    /** Compact, LLM-friendly description of an operation, with the request body schema expanded. */
    public Map<String, Object> describe(Operation o) {
        Map<String, Object> m = new LinkedHashMap<>();
        m.put("method", o.method());
        m.put("path", o.path());
        m.put("tags", o.tags());
        m.put("summary", o.summary());
        if (!o.description().isBlank()) {
            m.put("description", o.description());
        }
        List<Map<String, Object>> ps = new ArrayList<>();
        for (Param p : o.params()) {
            Map<String, Object> pm = new LinkedHashMap<>();
            pm.put("name", p.name());
            pm.put("in", p.in());
            pm.put("required", p.required());
            if (!p.type().isBlank()) {
                pm.put("type", p.type());
            }
            if (!p.description().isBlank()) {
                pm.put("description", p.description());
            }
            if (!p.enumValues().isEmpty()) {
                pm.put("enum", p.enumValues());
            }
            ps.add(pm);
        }
        m.put("parameters", ps);
        if (o.bodySchema() != null && !o.bodySchema().isMissingNode()) {
            m.put("requestBody", compact(o.bodySchema(), 0));
        }
        return m;
    }

    private Object compact(JsonNode schema, int depth) {
        if (schema == null || schema.isMissingNode()) {
            return "any";
        }
        if (schema.has("$ref")) {
            String ref = schema.get("$ref").asText();
            if (depth > 3) {
                return ref.substring(ref.lastIndexOf('/') + 1);
            }
            return compact(root.path("definitions").path(ref.substring(ref.lastIndexOf('/') + 1)), depth + 1);
        }
        String type = schema.path("type").asText("object");
        if ("array".equals(type)) {
            return List.of(compact(schema.path("items"), depth + 1));
        }
        if (schema.has("properties")) {
            Map<String, Object> props = new LinkedHashMap<>();
            schema.get("properties").fieldNames().forEachRemaining(
                    n -> props.put(n, compact(schema.get("properties").get(n), depth + 1)));
            return props;
        }
        if (schema.has("enum")) {
            List<String> values = new ArrayList<>();
            schema.get("enum").forEach(v -> values.add(v.asText()));
            return type + " enum" + values;
        }
        return type;
    }
}

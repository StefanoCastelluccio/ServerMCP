using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace CastGatekeeperMcp;

/// <summary>
/// Thin wrapper around <see cref="HttpClient"/> for the CAST Dashboards REST API.
/// Handles authentication, query-string construction, JSON pretty-printing, and error reporting.
/// Supports GET, POST, PUT and DELETE verbs; all write operations accept an optional JSON body.
/// </summary>
public sealed class CastApiClient(HttpClient http, ILogger<CastApiClient> logger)
{
    private static readonly JsonSerializerOptions PrettyJson = new() { WriteIndented = true };

    // ── Public verb helpers ────────────────────────────────────────────────────

    /// <summary>GET — query-string parameters, no body.</summary>
    public Task<string> GetAsync(
        string path,
        Dictionary<string, string?>? query = null,
        CancellationToken ct = default)
        => SendAsync(HttpMethod.Get, path, null, query, ct);

    /// <summary>POST — optional JSON body, no query string.</summary>
    public Task<string> PostAsync(
        string path,
        string? jsonBody = null,
        CancellationToken ct = default)
        => SendAsync(HttpMethod.Post, path, jsonBody, null, ct);

    /// <summary>PUT — optional JSON body, no query string.</summary>
    public Task<string> PutAsync(
        string path,
        string? jsonBody = null,
        CancellationToken ct = default)
        => SendAsync(HttpMethod.Put, path, jsonBody, null, ct);

    /// <summary>PUT — with query-string parameters and optional JSON body.</summary>
    public Task<string> PutAsync(
        string path,
        string? jsonBody,
        Dictionary<string, string?>? query,
        CancellationToken ct = default)
        => SendAsync(HttpMethod.Put, path, jsonBody, query, ct);

    /// <summary>DELETE — optional JSON body (required by some CAST endpoints).</summary>
    public Task<string> DeleteAsync(
        string path,
        string? jsonBody = null,
        CancellationToken ct = default)
        => SendAsync(HttpMethod.Delete, path, jsonBody, null, ct);

    // ── Core implementation ────────────────────────────────────────────────────

    private async Task<string> SendAsync(
        HttpMethod method,
        string path,
        string? jsonBody,
        Dictionary<string, string?>? query,
        CancellationToken ct)
    {
        // HttpClient BaseAddress ends with '/'; strip leading '/' to avoid root-relative resolution
        var cleanPath = path.TrimStart('/');
        var url = query is { Count: > 0 } ? cleanPath + "?" + BuildQueryString(query) : cleanPath;

        logger.LogDebug("{Method} {Url}", method.Method, url);

        var request = new HttpRequestMessage(method, url);
        if (jsonBody is not null)
            request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

        try
        {
            using var response = await http.SendAsync(request, ct);
            var body = await response.Content.ReadAsStringAsync(ct);

            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("API error {Status} for {Method} {Url}",
                    (int)response.StatusCode, method.Method, url);
                return $"API Error {(int)response.StatusCode}: {body}";
            }

            if (string.IsNullOrWhiteSpace(body))
                return $"Success ({(int)response.StatusCode})";

            // Pretty-print valid JSON; fall through to raw text otherwise
            try
            {
                using var doc = JsonDocument.Parse(body);
                return JsonSerializer.Serialize(doc.RootElement, PrettyJson);
            }
            catch (JsonException)
            {
                return body;
            }
        }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested)
        {
            logger.LogError("Request timed out: {Method} {Url}", method.Method, url);
            return "Error: Request timed out";
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Network error for {Method} {Url}", method.Method, url);
            return $"Network Error: {ex.Message}";
        }
    }

    private static string BuildQueryString(Dictionary<string, string?> query)
        => string.Join("&", query
            .Where(kv => kv.Value is not null)
            .Select(kv => $"{Uri.EscapeDataString(kv.Key)}={Uri.EscapeDataString(kv.Value!)}"));
}

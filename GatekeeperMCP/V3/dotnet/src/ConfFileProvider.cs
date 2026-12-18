using Microsoft.Extensions.Configuration;

namespace CastGatekeeperMcp;

/// <summary>
/// Adds a <c>configuration.conf</c> (key=value, dotted nesting) file as a configuration source.
/// Dotted keys are converted to colon-separated paths so they bind correctly to nested POCO classes.
/// Example: <c>http.port=3100</c> → key <c>http:port</c> → <see cref="AppConfig.Http.Port"/>.
/// Lines starting with # or ; are treated as comments.
/// </summary>
public sealed class ConfFileConfigurationSource(string path) : IConfigurationSource
{
    public IConfigurationProvider Build(IConfigurationBuilder builder)
        => new ConfFileConfigurationProvider(path);
}

public sealed class ConfFileConfigurationProvider(string path) : ConfigurationProvider
{
    public override void Load()
    {
        if (!File.Exists(path))
            return;

        foreach (var line in File.ReadAllLines(path))
        {
            var trimmed = line.Trim();

            // Skip blank lines and comments
            if (trimmed.Length == 0 || trimmed[0] is '#' or ';')
                continue;

            var sep = trimmed.IndexOf('=');
            if (sep <= 0)
                continue;

            // Convert dotted key to colon-separated path for .NET configuration binding
            var key   = trimmed[..sep].Trim().Replace('.', ':');
            var value = trimmed[(sep + 1)..].Trim();

            Data[key] = value;
        }
    }
}

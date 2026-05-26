namespace AgentBox.Configuration;

/// <summary>
/// Root configuration options for AgentBox.
/// </summary>
public class AgentBoxOptions
{
    /// <summary>
    /// The default provider name to use when none is explicitly specified.
    /// </summary>
    public string? DefaultProvider { get; set; }

    /// <summary>
    /// A dictionary of configured providers, keyed by a custom name.
    /// </summary>
    public Dictionary<string, ProviderOptions> Providers { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}

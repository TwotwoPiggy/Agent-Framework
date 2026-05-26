namespace AgentBox.Configuration;

/// <summary>
/// Options for configuring a specific AI provider.
/// </summary>
public class ProviderOptions
{
    /// <summary>
    /// Gets or sets the type of the provider.
    /// </summary>
    public ProviderType Type { get; set; } = ProviderType.OpenAICompatible;

    /// <summary>
    /// Gets or sets the base endpoint URL for the API.
    /// </summary>
    public string? Endpoint { get; set; }

    /// <summary>
    /// Gets or sets the model deployment name or ID.
    /// </summary>
    public string? Model { get; set; }

    /// <summary>
    /// Gets or sets the API key.
    /// </summary>
    public string? ApiKey { get; set; }
}

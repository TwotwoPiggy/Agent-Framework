using AgentBox.Configuration;
using AgentBox.Providers;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace AgentBox;

/// <summary>
/// A fluent builder for creating AI agents.
/// </summary>
public class AgentBoxBuilder
{
    private string _instructions = "You are a helpful AI assistant.";
    private string _name = "Agent";
    private string? _providerName;
    private string? _overrideModel;
    private string? _overrideApiKey;
    private ProviderOptions? _explicitOptions;

    /// <summary>
    /// Sets the system instructions for the agent.
    /// </summary>
    public AgentBoxBuilder WithInstructions(string instructions)
    {
        _instructions = instructions;
        return this;
    }

    /// <summary>
    /// Sets the name of the agent.
    /// </summary>
    public AgentBoxBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    /// <summary>
    /// Specifies which provider configuration to use from appsettings.json.
    /// </summary>
    public AgentBoxBuilder UseProvider(string providerName)
    {
        _providerName = providerName;
        return this;
    }

    /// <summary>
    /// Overrides the model specified in the configuration.
    /// </summary>
    public AgentBoxBuilder WithModel(string model)
    {
        _overrideModel = model;
        return this;
    }

    /// <summary>
    /// Overrides the API key specified in the configuration.
    /// </summary>
    public AgentBoxBuilder WithApiKey(string apiKey)
    {
        _overrideApiKey = apiKey;
        return this;
    }

    /// <summary>
    /// Explicitly configure an OpenAI compatible provider (e.g. DeepSeek, Qwen) without relying on appsettings.json.
    /// </summary>
    public AgentBoxBuilder UseOpenAICompatible(string endpoint, string apiKey, string model)
    {
        _explicitOptions = new ProviderOptions
        {
            Type = ProviderType.OpenAICompatible,
            Endpoint = endpoint,
            ApiKey = apiKey,
            Model = model
        };
        return this;
    }

    /// <summary>
    /// Builds the AIAgent instance.
    /// </summary>
    public AIAgent Build()
    {
        ProviderOptions options;

        if (_explicitOptions != null)
        {
            options = _explicitOptions;
        }
        else
        {
            var config = ConfigurationExtensions.GetAgentBoxOptions();
            var providerName = _providerName ?? config.DefaultProvider;

            if (string.IsNullOrWhiteSpace(providerName))
            {
                throw new InvalidOperationException("No provider name specified and no DefaultProvider found in AgentBox configuration.");
            }

            if (!config.Providers.TryGetValue(providerName, out var foundOptions))
            {
                throw new InvalidOperationException($"Provider '{providerName}' was not found in the AgentBox configuration.");
            }
            options = foundOptions;
        }

        return ProviderFactory.CreateAgent(options, _instructions, _name, _overrideModel, _overrideApiKey);
    }
}

using Microsoft.Agents.AI;

namespace AgentBox;

/// <summary>
/// Main static entry point for creating agents.
/// </summary>
public static class AgentFactory
{
    /// <summary>
    /// Creates a new builder for configuring an AIAgent fluently.
    /// </summary>
    public static AgentBoxBuilder CreateBuilder()
    {
        return new AgentBoxBuilder();
    }

    /// <summary>
    /// Quickly creates an AIAgent using the provided instructions and optional name/provider.
    /// Configuration is automatically loaded from appsettings.json.
    /// </summary>
    /// <param name="instructions">The system instructions for the agent.</param>
    /// <param name="name">The name of the agent (default: "Agent").</param>
    /// <param name="providerName">The name of the provider configuration to use. If null, the DefaultProvider is used.</param>
    /// <returns>A fully configured AIAgent ready to run.</returns>
    public static AIAgent Create(string instructions, string name = "Agent", string? providerName = null)
    {
        var builder = new AgentBoxBuilder()
            .WithInstructions(instructions)
            .WithName(name);

        if (providerName != null)
        {
            builder.UseProvider(providerName);
        }

        return builder.Build();
    }
}

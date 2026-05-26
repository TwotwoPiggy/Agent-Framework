using Microsoft.Extensions.Configuration;

namespace AgentBox.Configuration;

/// <summary>
/// Extension methods for loading AgentBox configuration.
/// </summary>
internal static class ConfigurationExtensions
{
    private static IConfigurationRoot? _lazyConfiguration;
    private static AgentBoxOptions? _lazyOptions;

    /// <summary>
    /// Builds a configuration object automatically from appsettings.json and environment variables.
    /// </summary>
    public static IConfiguration GetDefaultConfiguration()
    {
        if (_lazyConfiguration != null)
        {
            return _lazyConfiguration;
        }

        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Development"}.json", optional: true)
            .AddEnvironmentVariables();

        _lazyConfiguration = builder.Build();
        return _lazyConfiguration;
    }

    /// <summary>
    /// Gets the strongly typed AgentBoxOptions from the default configuration.
    /// </summary>
    public static AgentBoxOptions GetAgentBoxOptions()
    {
        if (_lazyOptions != null)
        {
            return _lazyOptions;
        }

        var config = GetDefaultConfiguration();
        _lazyOptions = new AgentBoxOptions();
        
        // Bind the "AgentBox" section to the options object
        config.GetSection("AgentBox").Bind(_lazyOptions);

        return _lazyOptions;
    }
}

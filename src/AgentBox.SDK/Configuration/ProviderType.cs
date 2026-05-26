namespace AgentBox.Configuration;

/// <summary>
/// Defines the supported AI model provider types.
/// </summary>
public enum ProviderType
{
    /// <summary>
    /// For models that support the standard OpenAI API protocol (e.g. DeepSeek, Qwen, GLM, MiniMax, Kimi, etc.)
    /// </summary>
    OpenAICompatible,

    /// <summary>
    /// For Anthropic Claude models.
    /// </summary>
    Anthropic,

    /// <summary>
    /// For Google Gemini models.
    /// </summary>
    Gemini,

    /// <summary>
    /// For Azure OpenAI service.
    /// </summary>
    AzureOpenAI,

    /// <summary>
    /// For official OpenAI models.
    /// </summary>
    OpenAI
}

using System.ClientModel;
using AgentBox.Configuration;
using Anthropic;
using Anthropic.Foundry;
using Azure.Identity;
using Google.GenAI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;

namespace AgentBox.Providers;

/// <summary>
/// Factory for creating AIAgent instances based on the provider configuration.
/// </summary>
internal static class ProviderFactory
{
    public static AIAgent CreateAgent(
        ProviderOptions options, 
        string instructions, 
        string name,
        string? overrideModel = null, 
        string? overrideApiKey = null)
    {
        var model = overrideModel ?? options.Model;
        if (string.IsNullOrWhiteSpace(model))
        {
            throw new ArgumentException("Model name must be provided either in configuration or explicitly via code.", nameof(options));
        }

        var apiKey = overrideApiKey ?? options.ApiKey;

        return options.Type switch
        {
            ProviderType.OpenAICompatible => CreateOpenAICompatibleAgent(options, model, apiKey, instructions, name),
            ProviderType.Anthropic => CreateAnthropicAgent(options, model, apiKey, instructions, name),
            ProviderType.Gemini => CreateGeminiAgent(options, model, apiKey, instructions, name),
            ProviderType.AzureOpenAI => CreateAzureOpenAIAgent(options, model, apiKey, instructions, name),
            ProviderType.OpenAI => CreateOpenAIAgent(options, model, apiKey, instructions, name),
            _ => throw new NotSupportedException($"Provider type '{options.Type}' is not supported.")
        };
    }

    private static AIAgent CreateOpenAICompatibleAgent(ProviderOptions options, string model, string? apiKey, string instructions, string name)
    {
        var clientOptions = new OpenAIClientOptions();
        if (!string.IsNullOrWhiteSpace(options.Endpoint))
        {
            clientOptions.Endpoint = new Uri(options.Endpoint);
        }

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new ArgumentException($"API key is required for provider type {ProviderType.OpenAICompatible}.");
        }

        var openAiClient = new OpenAIClient(new ApiKeyCredential(apiKey), clientOptions);
        return openAiClient.GetChatClient(model).AsAIAgent(instructions: instructions, name: name);
    }

    private static AIAgent CreateOpenAIAgent(ProviderOptions options, string model, string? apiKey, string instructions, string name)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new ArgumentException($"API key is required for provider type {ProviderType.OpenAI}.");
        }

        var openAiClient = new OpenAIClient(apiKey);
        return openAiClient.GetChatClient(model).AsAIAgent(instructions: instructions, name: name);
    }

    private static AIAgent CreateAnthropicAgent(ProviderOptions options, string model, string? apiKey, string instructions, string name)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new ArgumentException($"API key is required for provider type {ProviderType.Anthropic}.");
        }

        // If Endpoint/Resource is provided, assume Azure Foundry deployment
        if (!string.IsNullOrWhiteSpace(options.Endpoint))
        {
            var foundryClient = new AnthropicFoundryClient(new AnthropicFoundryApiKeyCredentials(apiKey, options.Endpoint));
            return foundryClient.AsAIAgent(model: model, instructions: instructions, name: name);
        }

        // Otherwise use the public Anthropic API
        var client = new AnthropicClient() { ApiKey = apiKey };
        return client.AsAIAgent(model: model, instructions: instructions, name: name);
    }

    private static AIAgent CreateGeminiAgent(ProviderOptions options, string model, string? apiKey, string instructions, string name)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new ArgumentException($"API key is required for provider type {ProviderType.Gemini}.");
        }

        var client = new Client(vertexAI: false, apiKey: apiKey);
        return new ChatClientAgent(client.AsIChatClient(model), name: name, instructions: instructions);
    }

    private static AIAgent CreateAzureOpenAIAgent(ProviderOptions options, string model, string? apiKey, string instructions, string name)
    {
        var clientOptions = new OpenAIClientOptions();
        if (!string.IsNullOrWhiteSpace(options.Endpoint))
        {
            clientOptions.Endpoint = new Uri(options.Endpoint);
        }
        else
        {
            throw new ArgumentException($"Endpoint is required for provider type {ProviderType.AzureOpenAI}.");
        }

        Azure.AI.OpenAI.AzureOpenAIClient client;
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            client = new Azure.AI.OpenAI.AzureOpenAIClient(new Uri(options.Endpoint), new DefaultAzureCredential());
        }
        else
        {
            client = new Azure.AI.OpenAI.AzureOpenAIClient(new Uri(options.Endpoint), new System.ClientModel.ApiKeyCredential(apiKey));
        }

        return client.GetChatClient(model).AsAIAgent(instructions: instructions, name: name);
    }
}

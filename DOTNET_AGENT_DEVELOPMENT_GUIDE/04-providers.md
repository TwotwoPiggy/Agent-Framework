# Microsoft Agent Framework - Agent Provider 后端提供�?
> 原始完整文档: [README.md](../README.md)
> 上一�? [03-core-concepts.md](./03-core-concepts.md)
> 下一�? [05-agent-building.md](./05-agent-building.md)

---

## 5. Agent Provider 后端提供�?
Agent Framework 支持多种后端提供者，通过统一�?`AsAIAgent()` API 创建代理�?
### 5.1 Azure OpenAI (Chat Completion)

```csharp
// RBAC 认证
AIAgent agent = new AzureOpenAIClient(
    new Uri(endpoint),
    new DefaultAzureCredential())
    .GetChatClient(deploymentName)
    .AsAIAgent(instructions: "...", name: "...");
```

### 5.2 Azure OpenAI (Responses API)

```csharp
AIAgent agent = new AzureOpenAIClient(endpoint, credential)
    .GetResponsesClient(deploymentName)
    .AsAIAgent(instructions: "...");
```

### 5.3 OpenAI

```csharp
AIAgent agent = new OpenAIClient(apiKey)
    .GetChatClient(modelName)
    .AsAIAgent(instructions: "...");
```

### 5.4 Anthropic

```csharp
AIAgent agent = new AnthropicClient(apiKey)
    .GetChatClient(modelName)
    .AsAIAgent(instructions: "...");
```

### 5.5 Google Gemini

```csharp
AIAgent agent = new GeminiClient(apiKey)
    .GetChatClient(modelName)
    .AsAIAgent(instructions: "...");
```

### 5.6 Ollama

```csharp
AIAgent agent = new OllamaApiClient(endpoint)
    .GetChatClient(modelName)
    .AsAIAgent(instructions: "...");
```

### 5.7 ONNX

```csharp
AIAgent agent = new OnnxRuntimeGenAIChatClient(modelPath)
    .AsAIAgent(instructions: "...");
```

### 5.8 Azure AI Project

```csharp
AIProjectClient projectClient = new(endpoint, credential);
AIAgent agent = projectClient.ProjectOpenAIClient
    .GetChatClient(deploymentName)
    .AsAIAgent(instructions: "...");
```

### 5.9 GitHub Copilot

```csharp
AIAgent agent = new GitHubCopilotClient(...)
    .GetChatClient(...)
    .AsAIAgent(instructions: "...");
```

### 5.10 远程代理 (A2A Proxy)

通过 A2A 协议将远程代理当作本地代理使用：

```csharp
AIAgent remoteAgent = new A2AAgentClient(...)
    .GetAIAgent("remote-agent-name");
```

### 5.11 托管 Foundry Agent

```csharp
AIAgent agent = new AIProjectClient(endpoint, credential)
    .GetAIAgentAsync("agent-id");
```

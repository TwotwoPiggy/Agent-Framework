# Microsoft Agent Framework - NuGet 包索引与环境配置

> 原始完整文档: [README.md](../README.md)
> 上一�? [13-declarative-and-evaluation.md](./13-declarative-and-evaluation.md)
> 下一�? [15-appendix.md](./15-appendix.md)

---

## 19. 完整 NuGet 包索�?
| Package | 用�?| 稳定�?|
|---------|------|--------|
| `Microsoft.Agents.AI.Abstractions` | 核心抽象 | 稳定 |
| `Microsoft.Agents.AI` | 基础�?(Builder, Extensions) | 稳定 |
| `Microsoft.Agents.AI.Workflows` | 工作流引�?| 实验�?|
| `Microsoft.Agents.AI.Workflows.Declarative` | 声明式工作流 (YAML) | 实验�?|
| `Microsoft.Agents.AI.DurableTask` | 持久化代理核�?| 预览 |
| `Microsoft.Agents.AI.Hosting` | 通用托管基础设施 | 预览 |
| `Microsoft.Agents.AI.Hosting.A2A` | A2A 协议托管 | 预览 |
| `Microsoft.Agents.AI.Hosting.AzureFunctions` | Azure Functions 托管 | 预览 |
| `Microsoft.Agents.AI.A2A` | A2A 通信协议 | 预览 |
| `Microsoft.Agents.AI.AGUI` | AGUI 前端通信 | 预览 |
| `Microsoft.Agents.AI.Hosting.OpenAI` | OpenAI Compatible API Hosting | 实验�?|
| `Microsoft.Agents.AI.Foundry` | Azure AI Foundry 集成 | 预览 |
| `Microsoft.Agents.AI.Foundry.Hosting` | Foundry 托管扩展 | 预览 |
| `Microsoft.Agents.AI.Declarative` | 声明式代�?(YAML) | 实验�?|
| `Microsoft.Agents.AI.Hyperlight` | CodeAct 代码执行 | 实验�?|
| `Microsoft.Agents.AI.Mem0` | Mem0 记忆 | 实验�?|
| `Microsoft.Agents.AI.Purview` | Microsoft Purview 数据治理 | 预览 |
| `Microsoft.Agents.AI.CosmosNoSql` | Cosmos DB 持久�?| 预览 |
| `Microsoft.Agents.AI.DevUI` | 开发调�?UI | 实验�?|
| `Microsoft.Agents.AI.GitHub.Copilot` | GitHub Copilot 集成 | 预览 |
| `Microsoft.Agents.AI.CopilotStudio` | Copilot Studio 集成 | 预览 |
| `Microsoft.Agents.AI.Anthropic` | Anthropic 后端支持 | 预览 |

---

## 20. 环境配置与开发环境搭�?
### 20.1 环境变量

| 变量 | 说明 | 示例 |
|------|------|------|
| `AZURE_OPENAI_ENDPOINT` | Azure OpenAI 端点 | `https://my-resource.openai.azure.com/` |
| `AZURE_OPENAI_DEPLOYMENT_NAME` | 部署名称 | `gpt-5.4-mini` |
| `AZURE_AI_PROJECT_ENDPOINT` | AI Project 端点 | `https://my-project.azure.com/` |
| `AZURE_AI_MODEL_DEPLOYMENT_NAME` | AI Project 模型部署名称 | `gpt-5.4-mini` |
| `AZURE_OPENAI_API_KEY` | API Key（备选认证） | `sk-xxx...` |

### 20.2 身份认证

推荐用于生产�?Azure RBAC 认证�?
```csharp
// 推荐：特定凭�?var credential = new ManagedIdentityCredential();

// 开发：Azure CLI
var credential = new AzureCliCredential();

// 开发：默认凭据链（方便但有延迟风险�?var credential = new DefaultAzureCredential();
```

### 20.3 Durable Task Scheduler (DTS)

用于持久化代理的本地开发：

```bash
docker run -d --name dts-emulator \
  -p 8080:8080 -p 8082:8082 \
  mcr.microsoft.com/dts/dts-emulator:latest

# Dashboard: http://localhost:8080
# API: http://localhost:8082
```

### 20.4 Nightly Builds 配置

```xml
<nuget.config>
  <packageSources>
    <add key="GitHubMicrosoft" value="https://nuget.pkg.github.com/microsoft/index.json" />
  </packageSources>
  <packageSourceMapping>
    <packageSource key="GitHubMicrosoft">
      <package pattern="*nightly" />
    </packageSource>
  </packageSourceMapping>
  <packageSourceCredentials>
    <GitHubMicrosoft>
      <add key="Username" value="<GitHub Username>" />
      <add key="ClearTextPassword" value="<Personal Access Token>" />
    </GitHubMicrosoft>
  </packageSourceCredentials>
</nuget.config>
```

### 20.5 快速开始工作流

```
1. 安装 .NET 10 SDK
2. 配置�?Azure OpenAI 资源
3. 创建 Console App: dotnet new console
4. 添加�? dotnet add package Microsoft.Agents.AI
            dotnet add package Azure.AI.OpenAI
            dotnet add package Azure.Identity
5. 设置环境变量:
   $env:AZURE_OPENAI_ENDPOINT = "..."
   $env:AZURE_OPENAI_DEPLOYMENT_NAME = "gpt-5.4-mini"
6. 编写代码 �?dotnet run
```

### 20.6 �?Semantic Kernel 迁移

关键映射表：

| Semantic Kernel | Agent Framework |
|----------------|-----------------|
| `ChatCompletionAgent` | `ChatClientAgent` |
| `AgentGroupChat` | `GroupChatWorkflowBuilder` |
| `SequentialSelectionStrategy` | `AgentWorkflowBuilder.BuildSequential()` |
| `KernelPlugin` | `AIFunctionFactory.Create()` + `Tools` |
| `ChatHistory` | `AgentSession` + Chat History |

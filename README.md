# Microsoft Agent Framework - .NET 开发指南

> 基于 Microsoft Agent Framework 项目源码、设计决策文档和官方示例的完整开发指南。

---

## 目录

1. [项目概述](#1-项目概述)
2. [核心架构](#2-核心架构)
3. [快速开始](#3-快速开始)
4. [核心概念深入解析](#4-核心概念深入解析)
5. [Agent Provider 后端提供者](#5-agent-provider-后端提供者)
6. [Agent 构建与扩展](#6-agent-构建与扩展)
7. [Workflow 工作流系统](#7-workflow-工作流系统)
8. [Durable Agents 持久化代理](#8-durable-agents-持久化代理)
9. [托管与部署](#9-托管与部署)
10. [A2A 代理间通信协议](#10-a2a-代理间通信协议)
11. [AGUI 前端通信协议](#11-agui-前端通信协议)
12. [CodeAct 代码执行](#12-codeact-代码执行)
13. [可观测性与 OpenTelemetry](#13-可观测性与-opentelemetry)
14. [安全与治理](#14-安全与治理)
15. [Memory 记忆系统](#15-memory-记忆系统)
16. [Agent Skills 技能系统](#16-agent-skills-技能系统)
17. [声明式代理 (Declarative Agents)](#17-声明式代理-declarative-agents)
18. [评估 (Evaluation)](#18-评估-evaluation)
19. [完整 NuGet 包索引](#19-完整-nuget-包索引)
20. [环境配置与开发环境搭建](#20-环境配置与开发环境搭建)

---

## 1. 项目概述

### 1.1 什么是 Microsoft Agent Framework

Microsoft Agent Framework 是一个用于构建、编排和部署 AI 代理的开源框架。它为 .NET 开发者提供了一套完整的工具和抽象，支持从简单的单代理应用到复杂的企业级多代理工作流。

### 1.2 核心特性

| 特性 | 说明 |
|------|------|
| **多 Provider 支持** | Azure OpenAI、OpenAI、Anthropic、Google Gemini、Ollama、ONNX、GitHub Copilot 等 |
| **会话管理** | 自动维护对话历史，支持序列化/反序列化 |
| **工作流编排** | Sequential、Concurrent、Handoff、GroupChat 等多种编排模式 |
| **持久化代理** | 基于 Durable Task 框架，支持进程重启后恢复 |
| **人机协同 (HITL)** | 函数调用审批、工具审批、工作流暂停等 |
| **结构化输出** | 支持 JSON Schema 输出格式 |
| **代理间通信** | A2A 协议实现代理间通信 |
| **前端通信** | AGUI 协议实现与前端 UI 的实时通信 |
| **可观测性** | OpenTelemetry 集成，支持分布式追踪 |
| **安全防护** | FIDES 提示注入防御、Purview 数据治理 |
| **CodeAct** | 沙箱化代码执行（Hyperlight 后端） |

### 1.3 项目目录结构

```
agent-framework/
├── dotnet/                          # .NET 实现
│   ├── src/                         # 核心源代码
│   │   ├── Microsoft.Agents.AI.Abstractions/  # 核心抽象
│   │   ├── Microsoft.Agents.AI/               # 基础库
│   │   ├── Microsoft.Agents.AI.Workflows/     # 工作流引擎
│   │   ├── Microsoft.Agents.AI.DurableTask/   # 持久化代理
│   │   ├── Microsoft.Agents.AI.Foundry/       # Foundry 集成
│   │   ├── Microsoft.Agents.AI.A2A/           # A2A 协议
│   │   ├── Microsoft.Agents.AI.AGUI/          # AGUI 协议
│   │   ├── Microsoft.Agents.AI.Hosting/       # 托管基础设施
│   │   ├── Microsoft.Agents.AI.Hosting.A2A/   # A2A 托管
│   │   ├── Microsoft.Agents.AI.Hosting.AzureFunctions/  # Azure Functions 托管
│   │   ├── Microsoft.Agents.AI.Hyperlight/    # CodeAct 沙箱
│   │   ├── Microsoft.Agents.AI.Mem0/          # Mem0 记忆
│   │   ├── Microsoft.Agents.AI.Purview/       # 数据治理
│   │   └── Microsoft.Agents.AI.DevUI/         # 调试 UI
│   └── samples/                     # 示例代码
│       ├── 01-get-started/          # 入门示例
│       ├── 02-agents/               # 代理概念深入
│       ├── 03-workflows/            # 工作流模式
│       ├── 04-hosting/              # 部署示例
│       └── 05-end-to-end/           # 端到端场景
├── docs/                            # 文档
│   ├── decisions/                   # 架构决策记录 (ADR)
│   ├── features/                    # 特性文档
│   ├── specs/                       # 规范文档
│   └── FAQS.md                      # 常见问题
└── python/                          # Python 实现
```

---

## 2. 核心架构

### 2.1 架构层次

```
┌─────────────────────────────────────────────────────┐
│   托管层 (Hosting)                                    │
│   Azure Functions / Console App / ASP.NET Core        │
├─────────────────────────────────────────────────────┤
│   通信协议层                                          │
│   A2A (Agent-to-Agent) / AGUI (Agent-to-UI)           │
├─────────────────────────────────────────────────────┤
│   工作流层 (Workflows)                                │
│   Sequential / Concurrent / Handoff / GroupChat       │
├─────────────────────────────────────────────────────┤
│   代理增强层                                          │
│   Middleware / ContextProvider / Skills / Tools       │
├─────────────────────────────────────────────────────┤
│   核心代理抽象 (AIAgent)                              │
│   Run / Stream / Session / Serialize                  │
├─────────────────────────────────────────────────────┤
│   后端提供者 (Provider)                               │
│   Azure OpenAI / OpenAI / Anthropic / Gemini / ONNX   │
└─────────────────────────────────────────────────────┘
```

### 2.2 AIAgent 核心抽象类

`AIAgent` 是所有代理的基类，定义了核心接口（位于 `Microsoft.Agents.AI.Abstractions`）：

```csharp
public abstract partial class AIAgent
{
    // 标识与元数据
    public string Id { get; }                          // 唯一标识符
    public virtual string? Name { get; }               // 人类可读的名称
    public virtual string? Description { get; }        // 代理用途描述
    public static AgentRunContext? CurrentRunContext { get; } // 当前运行上下文

    // 会话管理
    public ValueTask<AgentSession> CreateSessionAsync(...);          // 创建新会话
    public ValueTask<JsonElement> SerializeSessionAsync(...);        // 序列化会话状态
    public ValueTask<AgentSession> DeserializeSessionAsync(...);     // 反序列化会话

    // 运行方法（非流式）
    public Task<AgentResponse> RunAsync(string message, ...);
    public Task<AgentResponse> RunAsync(ChatMessage message, ...);
    public Task<AgentResponse> RunAsync(IEnumerable<ChatMessage> messages, ...);

    // 运行方法（流式）
    public IAsyncEnumerable<AgentResponseUpdate> RunStreamingAsync(string message, ...);
    public IAsyncEnumerable<AgentResponseUpdate> RunStreamingAsync(ChatMessage message, ...);
    public IAsyncEnumerable<AgentResponseUpdate> RunStreamingAsync(IEnumerable<ChatMessage> messages, ...);

    // 服务获取
    public virtual object? GetService(Type serviceType, object? serviceKey = null);
    public TService? GetService<TService>(object? serviceKey = null);

    // 子类必须实现的抽象方法
    protected abstract ValueTask<AgentSession> CreateSessionCoreAsync(...);
    protected abstract Task<AgentResponse> RunCoreAsync(...);
    protected abstract IAsyncEnumerable<AgentResponseUpdate> RunCoreStreamingAsync(...);
    protected abstract ValueTask<JsonElement> SerializeSessionCoreAsync(...);
    protected abstract ValueTask<AgentSession> DeserializeSessionCoreAsync(...);
}
```

### 2.3 关键类型说明

| 类型 | 说明 |
|------|------|
| `AIAgent` | 代理核心抽象基类 |
| `AgentSession` | 会话对象，维护对话历史与状态 |
| `AgentRunOptions` | 运行配置（工具列表、结构化输出等） |
| `AgentRunContext` | 运行时上下文（静态 AsyncLocal 传递） |
| `AgentResponse` | 非流式运行结果 |
| `AgentResponse<T>` | 泛型结构化输出结果 |
| `AgentResponseUpdate` | 流式运行中的增量更新 |
| `AIContextProvider` | 上下文提供者，注入指令/工具/资源 |
| `AIContext` | 聚合的上下文信息 |
| `ChatHistoryProvider` | 对话历史存储抽象 |

### 2.4 核心 NuGet 包依赖关系

```
Microsoft.Agents.AI.Abstractions     ← 核心抽象（无重量级依赖）
         ▲
         ├── Microsoft.Agents.AI     ← 基础库（AIAgentBuilder, AgentExtensions）
         ├── Microsoft.Agents.AI.Workflows  ← 工作流系统
         ├── Microsoft.Agents.AI.DurableTask ← 持久化代理
         ├── Microsoft.Agents.AI.Foundry     ← Foundry 集成
         ├── Microsoft.Agents.AI.A2A         ← A2A 通信
         ├── Microsoft.Agents.AI.AGUI        ← AGUI 通信
         └── ...更多扩展包
```

---

## 3. 快速开始

### 3.1 Hello Agent — 第一个代理

最简示例：创建代理并发送消息。

```csharp
using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Agents.AI;
using OpenAI.Chat;

var endpoint = Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT")!;
var deploymentName = Environment.GetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT_NAME") ?? "gpt-5.4-mini";

AIAgent agent = new AzureOpenAIClient(
    new Uri(endpoint),
    new DefaultAzureCredential())
    .GetChatClient(deploymentName)
    .AsAIAgent(instructions: "You are good at telling jokes.", name: "Joker");

// 非流式调用
Console.WriteLine(await agent.RunAsync("Tell me a joke about a pirate."));

// 流式调用
await foreach (var update in agent.RunStreamingAsync("Tell me a joke about a pirate."))
{
    Console.WriteLine(update);
}
```

> **环境变量要求**: `AZURE_OPENAI_ENDPOINT` — Azure OpenAI 服务端点地址。

### 3.2 添加工具 (Function Tools)

使用 `AIFunctionFactory.Create()` 创建工具函数，通过 `AsAIAgent()` 的 `tools` 参数注入：

```csharp
using System.ComponentModel;
using Microsoft.Extensions.AI;

[Description("Get the weather for a given location.")]
static string GetWeather([Description("The location to get the weather for.")] string location)
    => $"The weather in {location} is cloudy with a high of 15°C.";

AIAgent agent = chatClient.AsAIAgent(
    instructions: "You are a helpful assistant",
    tools: [AIFunctionFactory.Create(GetWeather)]);

Console.WriteLine(await agent.RunAsync("What is the weather like in Amsterdam?"));
```

### 3.3 多轮对话 (Multi-turn)

使用 `AgentSession` 维护对话上下文：

```csharp
AIAgent agent = chatClient.AsAIAgent(
    instructions: "You are good at telling jokes.", name: "Joker");

// 创建会话，后续调用在同一会话上进行
AgentSession session = await agent.CreateSessionAsync();

Console.WriteLine(await agent.RunAsync("Tell me a joke about a pirate.", session));
Console.WriteLine(await agent.RunAsync("Now add some emojis to the joke.", session));

// 流式多轮
session = await agent.CreateSessionAsync();
await foreach (var update in agent.RunStreamingAsync("Tell me a joke.", session))
    Console.WriteLine(update);
await foreach (var update in agent.RunStreamingAsync("Make it funnier.", session))
    Console.WriteLine(update);
```

### 3.4 自定义 Memory 组件

通过实现 `AIContextProvider` 创建记忆组件，并将会话序列化以实现持久化：

```csharp
// 创建 memory 组件
var memory = new UserInfoMemory(chatClient.AsIChatClient());

AIAgent agent = chatClient.AsAIAgent(new ChatClientAgentOptions()
{
    ChatOptions = new() { Instructions = "You are a friendly assistant." },
    AIContextProviders = [memory]
});

// 使用会话记忆
AgentSession session = await agent.CreateSessionAsync();
Console.WriteLine(await agent.RunAsync("My name is Alice", session));

// 序列化会话以持久化记忆
JsonElement sessionJson = await agent.SerializeSessionAsync(session);

// 后续反序列化恢复
var restoredSession = await agent.DeserializeSessionAsync(sessionJson);
Console.WriteLine(await agent.RunAsync("What is my name?", restoredSession));
```

自定义 Provider 的核心模式：

```csharp
internal sealed class UserInfoMemory : AIContextProvider
{
    private readonly ProviderSessionState<UserInfo> _sessionState;

    public override IReadOnlyList<string> StateKeys => [ _sessionState.StateKey ];

    // 每次代理运行前，注入指令上下文
    protected override ValueTask<AIContext> ProvideAIContextAsync(
        InvokingContext context, CancellationToken ct)
    {
        var userInfo = _sessionState.GetOrInitializeState(context.Session);
        // 返回 AIContext，包含额外的 Instructions
        return new ValueTask<AIContext>(new AIContext
        {
            Instructions = userInfo.UserName is not null
                ? $"The user's name is {userInfo.UserName}."
                : "Ask the user for their name."
        });
    }

    // 每次代理运行后，从消息中提取信息并存储
    protected override async ValueTask StoreAIContextAsync(
        InvokedContext context, CancellationToken ct)
    {
        // 分析消息、提取信息、保存到 Session State
    }
}
```

### 3.5 第一个 Workflow

Executor 是工作流的基本执行单元，Edge 定义连接关系：

```csharp
using Microsoft.Agents.AI.Workflows;

// 创建 Executor（数据 → 大写）
Func<string, string> uppercaseFunc = s => s.ToUpperInvariant();
var uppercase = uppercaseFunc.BindAsExecutor("UppercaseExecutor");

// 自定义 Executor（大写 → 反转）
var reverse = new ReverseTextExecutor();

// 构建工作流：uppercase → reverse
WorkflowBuilder builder = new(uppercase);
builder.AddEdge(uppercase, reverse).WithOutputFrom(reverse);
var workflow = builder.Build();

// 执行
await using Run run = await InProcessExecution.RunAsync(workflow, "Hello, World!");
```

### 3.6 托管代理 (Azure Functions)

```csharp
using Microsoft.Agents.AI.Hosting.AzureFunctions;
using Microsoft.Azure.Functions.Worker.Builder;

AIAgent agent = new AzureOpenAIClient(...).GetChatClient(...).AsAIAgent(...);

using IHost app = FunctionsApplication
    .CreateBuilder(args)
    .ConfigureFunctionsWebApplication()
    .ConfigureDurableAgents(options =>
        options.AddAIAgent(agent, timeToLive: TimeSpan.FromHours(1)))
    .Build();
app.Run();

// 自动生成端点: POST http://localhost:7071/api/agents/{agentName}/run
```

---

## 4. 核心概念深入解析

### 4.1 AgentSession — 会话管理

`AgentSession` 是会话的核心抽象，维护：
- 对话历史 (Chat History)
- 状态包 (StateBag) — 用于 Provider 存储状态
- 会话元数据

```csharp
// 创建新会话
AgentSession session = await agent.CreateSessionAsync();

// 跨多个 Run 保持上下文
await agent.RunAsync("Hello", session);
await agent.RunAsync("What did I just say?", session); // 代理会记得上下文

// 序列化与恢复
JsonElement saved = await agent.SerializeSessionAsync(session);
AgentSession restored = await agent.DeserializeSessionAsync(saved);
```

### 4.2 AgentRunOptions — 运行配置

```csharp
public class AgentRunOptions
{
    public ChatOptions? ChatOptions { get; set; }        // 聊天参数（Temperature等）
    public IList<AITool>? Tools { get; set; }            // 可用工具列表
    public ChatResponseFormat? ResponseFormat { get; set; } // 结构化输出格式
}
```

### 4.3 AgentResponse — 响应处理

```csharp
// 基本响应
AgentResponse response = await agent.RunAsync("Hello");
Console.WriteLine(response.Text);          // 文本内容
foreach (var content in response.Contents) // 内容列表（文本、函数调用等）

// 结构化输出
AgentResponse<MyOutputType> typed = await agent.RunAsync<MyOutputType>("...");
MyOutputType result = typed.Result;        // 强类型结果

// 流式响应
await foreach (AgentResponseUpdate update in agent.RunStreamingAsync("..."))
{
    Console.Write(update.Text);
}
```

### 4.4 AIContextProvider — 上下文注入

AIContextProvider 是扩展代理能力的主要方式，通过两个钩子方法运行：

```
┌────────────────────────────────────────────┐
│  ProvideAIContextAsync() — 运行前           │
│  → 注入 Instructions、Tools、Resources     │
├────────────────────────────────────────────┤
│  RunCoreAsync() — 代理执行                  │
├────────────────────────────────────────────┤
│  StoreAIContextAsync() — 运行后             │
│  → 提取信息、更新 State                    │
└────────────────────────────────────────────┘
```

```csharp
// 在构造代理时注册 Provider
var agent = chatClient.AsAIAgent(new ChatClientAgentOptions
{
    AIContextProviders = [myProvider]
});
```

### 4.5 AgentRunContext — 运行时上下文

通过静态属性在整个运行时上下文中传递：

```csharp
AIAgent.CurrentRunContext    // 当前运行的上下文
```

### 4.6 GetService — 服务获取

```csharp
// 从代理中获取特定服务
var chatClient = agent.GetService<IChatClient>();
var metadata = agent.GetService<AIAgentMetadata>();
```

---

## 5. Agent Provider 后端提供者

Agent Framework 支持多种后端提供者，通过统一的 `AsAIAgent()` API 创建代理。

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

---

## 6. Agent 构建与扩展

### 6.1 AIAgentBuilder — 管道构建

`AIAgentBuilder` 允许构建代理管道，在前/后处理链中插入中间件：

```csharp
var builder = new AIAgentBuilder(innerAgent)
    .Use(async (messages, session, options, next, ct) =>
    {
        // 前置处理
        Console.WriteLine("Before agent run");
        
        // 调用内部代理
        await next(messages, session, options, ct);
        
        // 后置处理
        Console.WriteLine("After agent run");
    })
    .UseAIContextProviders(myProvider1, myProvider2);

AIAgent pipedAgent = builder.Build();
```

### 6.2 中间件 (Middleware)

通过 `AIAgentBuilder.Use()` 添加中间件处理逻辑：

```csharp
var agent = new AIAgentBuilder(baseAgent)
    .Use(runFunc: async (messages, session, options, innerAgent, ct) =>
    {
        // 修改消息、记录日志等
        var response = await innerAgent.RunAsync(messages, session, options, ct);
        // 修改响应等
        return response;
    })
    .Build();
```

### 6.3 结构化输出 (Structured Output)

框架支持通过 `RunAsync<T>()` 和 `ResponseFormat` 获取结构化输出：

```csharp
// 方式一：泛型 RunAsync
AgentResponse<WeatherReport> response = await agent.RunAsync<WeatherReport>(
    "What's the weather?", session);

// 方式二：通过 ChatOptions 配置
var options = new AgentRunOptions
{
    ChatOptions = new ChatOptions
    {
        ResponseFormat = ChatResponseFormat.ForJsonSchema(
            schemaName: "weather_report",
            schema: BinaryData.FromString(jsonSchema))
    }
};
var response = await agent.RunAsync("...", session, options);
```

### 6.4 函数工具 (Function Tools)

创建 `AIFunction` 的方式：

```csharp
// 方式一：静态方法 + AIFunctionFactory
[Description("Gets weather for a location")]
static string GetWeather([Description("The location")] string location) => "...";
var weatherTool = AIFunctionFactory.Create(GetWeather);

// 方式二：实例方法
var plugin = new WeatherPlugin();
var tool = AIFunctionFactory.Create(plugin.GetWeather);

// 方式三：委托
var tool = AIFunctionFactory.Create(
    (string location) => $"Weather for {location} is sunny",
    name: "get_weather",
    description: "Gets weather information");

// 注册到代理
AIAgent agent = chatClient.AsAIAgent(
    tools: [weatherTool, tool]);
```

### 6.5 函数工具审批 (Tool Approval)

使用 `ApprovalRequiredAIFunction` 包装需要审批的工具：

```csharp
var sensitiveTool = new ApprovalRequiredAIFunction(
    AIFunctionFactory.Create(DeleteRecords, name: "delete_records"));

AIAgent agent = chatClient.AsAIAgent(
    tools: [sensitiveTool]);
// 代理调用此工具前需要用户审批
```

### 6.6 代理作为 Function Tool

一个代理可以被包装为另一个代理的工具：

```csharp
// 子代理作为工具
AIAgent translateAgent = ...;
AIFunction translateTool = translateAgent.AsAIFunction(
    "translate", "Translates text to target language");

// 主代理使用子代理
AIAgent mainAgent = chatClient.AsAIAgent(
    tools: [translateTool]);
```

### 6.7 代理作为 MCP Tool

通过 MCP (Model Context Protocol) 暴露代理：

```csharp
// 以 MCP Server 方式暴露代理
McpServer server = new();
server.AddAIAgentTool(agent, "get-weather", "Weather tool");
```

### 6.8 插件 (Plugins)

通过 DI 注册插件工具集：

```csharp
services.AddScoped<WeatherPlugin>();
services.AddScoped<EmailPlugin>();

// 在构造代理时注入
services.AddAIAgent(builder =>
{
    builder.FromChatClient(client)
        .WithInstructions("...")
        .WithToolsFrom<WeatherPlugin>()
        .WithToolsFrom<EmailPlugin>();
});
```

### 6.9 对话历史持久化

支持自定义 ChatHistoryProvider：

```csharp
// 自定义存储
var cosmosProvider = new CosmosChatHistoryProvider(connectionString, dbName);

AIAgent agent = chatClient.AsAIAgent(new ChatClientAgentOptions
{
    ChatHistoryProvider = cosmosProvider
});
```

### 6.10 对话压缩 (Chat Reduction / Compaction)

自动压缩对话历史以适应 token 限制：

```csharp
// 通过配置启用压缩策略
var agent = chatClient.AsAIAgent(new ChatClientAgentOptions
{
    CompactionStrategy = new SummarizeCompactionStrategy(chatClient)
});
```

---

## 7. Workflow 工作流系统

### 7.1 核心概念

| 概念 | 说明 |
|------|------|
| `Workflow` | 工作流拓扑定义 |
| `Executor` | 工作流的执行单元（处理输入，产生输出） |
| `Edge` | Executor 之间的数据流连接 |
| `WorkflowBuilder` | 工作流构建器 |
| `InProcessExecution` | 进程内工作流执行引擎 |
| `EdgeKind` | 边类型：`Direct` / `FanOut` / `FanIn` |
| `TurnToken` | 触发 Agent 执行的信号 |
| `WorkflowEvent` | 工作流运行时事件 |

### 7.2 基本用法

```csharp
// 创建 Executor
var exec1 = new MyExecutor1();
var exec2 = new MyExecutor2();

// 构建工作流
var workflow = new WorkflowBuilder(exec1)     // 起始 Executor
    .AddEdge(exec1, exec2)                    // 连接：exec1 → exec2
    .WithOutputFrom(exec2)                    // 输出来自 exec2
    .Build();

// 运行
await using Run run = await InProcessExecution.RunAsync(workflow, inputData);
```

### 7.3 Streaming 工作流

实时查看工作流执行进度：

```csharp
await using StreamingRun run = await InProcessExecution.RunStreamingAsync(
    workflow, input: "Hello, World!");

await foreach (WorkflowEvent evt in run.WatchStreamAsync())
{
    if (evt is ExecutorCompletedEvent completed)
        Console.WriteLine($"{completed.ExecutorId}: {completed.Data}");
    else if (evt is WorkflowErrorEvent error)
        Console.Error.WriteLine(error.Exception);
}
```

### 7.4 Agents in Workflow — 代理作为 Executor

AIAgent 可以直接绑定为 Workflow Executor：

```csharp
// 创建代理并转换为 Executor
AIAgent frenchAgent = GetTranslationAgent("French", chatClient);

// 构建工作流
var workflow = new WorkflowBuilder(frenchAgent)
    .AddEdge(frenchAgent, spanishAgent)
    .AddEdge(spanishAgent, englishAgent)
    .Build();

// 运行时需要发送 TurnToken 触发代理
await using StreamingRun run = await InProcessExecution.RunStreamingAsync(workflow, messages);
await run.TrySendMessageAsync(new TurnToken(emitEvents: true));
```

### 7.5 预构建工作流模式

`AgentWorkflowBuilder` 提供了四种预构建模式：

#### Sequential（顺序链式）

```csharp
var workflow = AgentWorkflowBuilder.BuildSequential(
    agents: [agent1, agent2, agent3]);
```

#### Concurrent（并发汇聚）

```csharp
var workflow = AgentWorkflowBuilder.BuildConcurrent(
    agents: [physicist, chemist],
    aggregator: results => /* 合并多个代理的输出 */);
```

#### Handoff（基于切换路由）

```csharp
ChatClientAgent triageAgent = new(...);
ChatClientAgent mathTutor = new(...);
ChatClientAgent historyTutor = new(...);

var workflow = AgentWorkflowBuilder
    .CreateHandoffBuilderWith(triageAgent)
    .WithHandoffs(triageAgent, [mathTutor, historyTutor])
    .WithHandoffs([mathTutor, historyTutor], triageAgent)
    .Build();
```

#### GroupChat（群组聊天）

```csharp
var workflow = AgentWorkflowBuilder
    .CreateGroupChatBuilderWith(agents => 
        new RoundRobinGroupChatManager(agents) { MaximumIterationCount = 5 })
    .AddParticipants([agent1, agent2, agent3])
    .Build();
```

### 7.6 EdgeKind — 边的类型

```csharp
public enum EdgeKind
{
    Direct,    // 一对一连接
    FanOut,    // 一对多广播
    FanIn      // 多对一汇聚
}
```

- `Direct`: `builder.AddEdge(from, to)`
- `FanOut`: `builder.AddFanOutEdge(from, [to1, to2, to3])`
- `FanIn`: `builder.AddFanInBarrierEdge([from1, from2], to)`

### 7.7 Executor 开发

自定义 Executor 继承 `Executor<TInput, TOutput>`：

```csharp
internal sealed class ReverseTextExecutor : Executor<string, string>
{
    public ReverseTextExecutor() : base("ReverseTextExecutor") { }

    public override ValueTask<string> HandleAsync(
        string message, IWorkflowContext context, CancellationToken ct)
    {
        return ValueTask.FromResult(string.Concat(message.Reverse()));
    }
}
```

无输出类型的 Executor：

```csharp
internal sealed class MyExecutor : Executor<string>
{
    public MyExecutor() : base("MyExecutor") { }

    public override async ValueTask HandleAsync(
        string message, IWorkflowContext context, CancellationToken ct)
    {
        // 处理消息，可能通过 context.SendMessageAsync() 发送消息
    }
}
```

### 7.8 Loop（循环）

通过闭合边实现循环：

```csharp
var workflow = new WorkflowBuilder(guessExecutor)
    .AddEdge(guessExecutor, judgeExecutor)
    .AddEdge(judgeExecutor, guessExecutor)   // 回路
    .WithOutputFrom(judgeExecutor)
    .Build();
```

### 7.9 ConditionalEdges（条件分支）

```csharp
builder.AddConditionalEdge(from, [
    (condition1, to1),
    (condition2, to2),
    (default, to3)
]);
```

### 7.10 Workflow as Agent

将整个工作流封装为代理，提供统一的对话接口：

```csharp
var workflow = WorkflowFactory.BuildWorkflow(chatClient);

// 转换工作流为代理
var agent = workflow.AsAIAgent("workflow-agent", "Workflow Agent");
var session = await agent.CreateSessionAsync();

// 像普通代理一样交互
await foreach (var update in agent.RunStreamingAsync("Hello", session))
{
    Console.Write(update.Text);
}
```

> **注意**: 可复用的 Stateful Executor 需要实现 `IResettableExecutor` 以支持多次工作流运行。

### 7.11 声明式工作流 (YAML-based)

通过 YAML 文件定义工作流拓扑，框架自动解析：

```csharp
// CustomerSupport.yaml 定义工作流：
// SelfServiceAgent → TicketingAgent → TicketRoutingAgent
//   → WindowsSupportAgent → TicketResolutionAgent → TicketEscalationAgent

WorkflowFactory factory = new("CustomerSupport.yaml", foundryEndpoint)
{
    Functions = [AIFunctionFactory.Create(plugin.CreateTicket)]
};
Workflow workflow = factory.CreateWorkflow();
```

声明式工作流支持：
- **StructuredInputs**: 定义代理的结构化输入参数
- **TextOptions**: JSON Schema 输出格式定义
- **工具绑定**: 每个代理独立绑定函数工具
- **条件边**: 基于结构化输出的条件路由

### 7.12 Checkpoint（检查点）

工作流支持检查点和恢复，适用于长期运行或需要暂停的场景：

```csharp
// 获取工作流检查点
CheckpointInfo checkpoint = await run.GetCheckpointAsync();

// 保存检查点
await checkpointManager.SaveAsync(checkpoint);

// 后续恢复
await checkpointManager.ResumeAsync(savedCheckpoint);
```

---

## 8. Durable Agents 持久化代理

### 8.1 概述

| 特性 | 普通代理 | 持久化代理 |
|------|---------|-----------|
| 对话历史 | 仅内存 | 持久化存储 |
| 崩溃恢复 | 状态丢失 | 自动恢复 |
| 多实例扩展 | 不支持 | 任意 Worker 可恢复 |
| 多代理编排 | 手动协调 | 确定性、支持检查点 |
| Human-in-the-loop | 进程必须存活 | 可等待数天/周零计算 |

### 8.2 架构

```
Client → DurableAIAgentProxy → DurableTaskClient (Signal) → AgentEntity → WrappedAIAgent
                                              ↑ Poll                     ↑
                                         Checkpoint               Persist State
```

关键类型：

| 类型 | 用途 |
|------|------|
| `DurableAIAgent` | 编排内使用的代理（调用通过实体 API 进行检查点） |
| `DurableAIAgentProxy` | 编排外使用的代理（通过 HTTP/console 调用） |
| `AgentEntity` | 承载真实代理的 TaskEntity |
| `DurableAgentSession` | 携带 AgentSessionId 的会话 |

### 8.3 NuGet 包

| Package | Purpose |
|---------|---------|
| `Microsoft.Agents.AI.DurableTask` | 核心持久化类型 |
| `Microsoft.Agents.AI.Hosting.AzureFunctions` | Azure Functions 托管集成 |

### 8.4 Azure Functions 托管

```csharp
using IHost app = FunctionsApplication
    .CreateBuilder(args)
    .ConfigureFunctionsWebApplication()
    .ConfigureDurableAgents(options =>
        options.AddAIAgent(agent, timeToLive: TimeSpan.FromHours(1)))
    .Build();
app.Run();

// 自动生成端点：
//   POST /api/agents/{agentName}/run
//   支持 thread_id 参数和 x-ms-thread-id 响应头
//   支持 fire-and-forget: x-ms-wait-for-response: false → HTTP 202
```

### 8.5 Console App 托管

```csharp
IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureServices(services =>
    {
        services.ConfigureDurableAgents(
            options => options.AddAIAgent(agent),
            workerBuilder: b => b.UseDurableTaskScheduler(connectionString),
            clientBuilder: b => b.UseDurableTaskScheduler(connectionString));
    })
    .Build();
```

### 8.6 确定性的多代理编排

在编排函数中使用持久化代理：

```csharp
static async Task<string> WritingOrchestration(TaskOrchestrationContext context)
{
    DurableAIAgent writer = context.GetAgent("WriterAgent");
    AgentSession session = await writer.CreateSessionAsync();

    // 第一次调用
    AgentResponse<TextResponse> draft = await writer.RunAsync<TextResponse>(
        message: "Write a concise inspirational sentence about learning.",
        session: session);

    // 第二次调用 — 代理能看到完整对话历史
    AgentResponse<TextResponse> refined = await writer.RunAsync<TextResponse>(
        message: $"Improve this: {draft.Result.Text}",
        session: session);

    return refined.Result.Text;
}
```

### 8.7 编排模式

| 模式 | 描述 |
|------|------|
| Sequential (Chaining) | 代理按顺序调用，传递输出 |
| Parallel (Fan-out/Fan-in) | 多个代理并发运行，聚合结果 |
| Conditional | 基于结构化输出分支 |
| Human-in-the-Loop | 暂停等待外部事件（审批、反馈），支持超时 |

### 8.8 可靠的 Streaming

持久化代理通过 `IAgentResponseHandler` 支持可靠流式输出（如推送到 Redis Stream）：

```csharp
public interface IAgentResponseHandler
{
    // 处理流式更新
    Task OnUpdateAsync(AgentResponseUpdate update);
}
```

### 8.9 会话 TTL (Time-To-Live)

```csharp
options.AddAIAgent(agent, timeToLive: TimeSpan.FromHours(1));
```

会话在 TTL 后自动清理。

---

## 9. 托管与部署

### 9.1 托管模型概览

| 托管方式 | 场景 | 包 |
|---------|------|-----|
| Azure Functions | 无服务器生产部署 | `Microsoft.Agents.AI.Hosting.AzureFunctions` |
| Console App + DTS | 本地开发、持久化控制台 | `Microsoft.Agents.AI.DurableTask` |
| ASP.NET Core | Web API / MVC 集成 | `Microsoft.Agents.AI.Hosting` |
| Hosted Agent | Agent-as-Service | `Microsoft.Agents.AI.Hosting` + Protocol |

### 9.2 HostedAgent 基础托管

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHostedAgent(agent, "MyAgent", options =>
{
    options.WithA2A();          // A2A 协议
    options.WithAGUI();         // AGUI 协议
    options.WithOpenAICompat(); // OpenAI Compatible API
});

var app = builder.Build();
app.MapHostedAgents();
app.Run();
```

### 9.3 DevUI — 开发调试 UI

`DevUI` 提供了一个可视化的开发调试界面，可在 Aspire 集成中使用：

```csharp
var builder = DistributedApplication.CreateBuilder(args);

builder.AddAgent(agent, "MyAgent")
    .WithDevUI();  // 启用调试 UI

// DevUI 可视化代理实体和工作流拓扑
```

### 9.4 M365 Agent 集成

创建可部署到 M365 的代理：

```csharp
using Microsoft.Agents.AI;
using Microsoft.Extensions.Hosting;

var builder = AFAgentApplication.CreateBuilder(args);

AFAgentApplication app = builder.Build();
app.Run();
```

需要 `appManifest/manifest.json` 定义代理清单。

---

## 10. A2A 代理间通信协议

### 10.1 概述

A2A (Agent-to-Agent) 协议实现代理之间的通信，一个代理可以作为服务端暴露，另一个作为客户端调用。

### 10.2 A2A Server

```csharp
// 暴露代理为 A2A 服务
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddA2AServer(options =>
{
    options.AddAIAgent(agent, "weather-agent");
});
var app = builder.Build();
app.MapA2AServer();
app.Run();
```

### 10.3 A2A Client

```csharp
// 远程调用代理
var client = new A2AHttpClient(baseUrl);
AIAgent remoteAgent = client.AsAIAgent("weather-agent");

// 如同本地代理一样使用
var response = await remoteAgent.RunAsync("What's the weather?");
```

### 10.4 高级 A2A 功能

- **协议选择**: HTTP/JSON、gRPC 等多协议
- **流重连**: 流的断线重连
- **轮询模式**: 长任务完成轮询

---

## 11. AGUI 前端通信协议

### 11.1 概述

AGUI 协议实现代理与前端 UI 的实时通信，支持事件流、前端工具、状态管理等。

### 11.2 基础架构

```
┌─────────┐    SSE/WebSocket    ┌─────────┐
│ Client  │◄──────────────────►│ Server  │
│ (UI)    │   AGUI Protocol    │ (Agent) │
└─────────┘                     └─────────┘
```

### 11.3 Server 端

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAGUIServer(options =>
{
    options.AddAIAgent(agent);
});
var app = builder.Build();
app.MapAGUI();
app.Run();
```

### 11.4 Client 端

```csharp
var client = new AGUIChatClient("http://localhost:5000/agui");

await foreach (var evt in client.RunAsync("Hello"))
{
    Console.WriteLine(evt);
}
```

### 11.5 事件类型

| 事件 | 说明 |
|------|------|
| `RunStartedEvent` | 运行开始 |
| `RunFinishedEvent` | 运行结束 |
| `TextMessageStartEvent` | 文本消息开始 |
| `TextMessageContentEvent` | 文本增量 |
| `TextMessageEndEvent` | 文本消息结束 |
| `ToolCallStartEvent` | 工具调用开始 |
| `ToolCallArgsEvent` | 工具参数 |
| `ToolCallEndEvent` | 工具调用结束 |
| `ToolCallResultEvent` | 工具结果 |
| `StateSnapshotEvent` | 状态快照 |
| `StateDeltaEvent` | 状态增量 |
| `ReasoningStartEvent` | 推理开始 |
| `ReasoningEndEvent` | 推理结束 |
| `RunErrorEvent` | 运行错误 |

### 11.6 高级场景

- **Backend Tools**: 服务端工具调用
- **Frontend Tools**: 客户端工具交互
- **Human-in-the-Loop**: 人工审批工作流
- **State Management**: 客户端/服务端共享状态

---

## 12. CodeAct 代码执行

### 12.1 概述

CodeAct 允许代理在安全的 Hyperlight 沙箱中执行代码。支持两种模式：
- **Interpreter 模式**: 仅代码执行，无外部工具
- **Tool-Enabled 模式**: 代码执行过程中可调用注入的工具

### 12.2 Tool-Enabled 模式

```csharp
var fetchDocs = AIFunctionFactory.Create(FetchDocs, name: "fetch_docs");
var queryData = AIFunctionFactory.Create(QueryData, name: "query_data");

var codeact = new HyperlightCodeActProvider(new HyperlightCodeActProviderOptions
{
    Tools = [fetchDocs, queryData],
    WorkspaceRoot = "./workdir",
    AllowedDomains = [new AllowedDomain("api.github.com", ["GET"])],
});

// 直接工具（不在 CodeAct 中）
var sendEmail = AIFunctionFactory.Create(SendEmail, name: "send_email");

var agent = chatClient.AsAIAgent(
    instructions: "You are a helpful assistant.",
    options: new ChatClientAgentOptions
    {
        Tools = [sendEmail],  // Direct-only tool
        AIContextProviders = [codeact],
    });
```

### 12.3 Interpreter 模式

```csharp
var codeact = new HyperlightCodeActProvider(new HyperlightCodeActProviderOptions
{
    WorkspaceRoot = "./data",
});

var agent = chatClient.AsAIAgent(
    instructions: "You are a code interpreter.",
    options: new ChatClientAgentOptions
    {
        AIContextProviders = [codeact],
    });
```

### 12.4 手动静态连线

```csharp
using var executeCode = new HyperlightExecuteCodeFunction(
    new HyperlightCodeActProviderOptions
    {
        Tools = [fetchDocs, queryData],
        WorkspaceRoot = "./workdir",
    });

var codeactInstructions = executeCode.BuildInstructions(toolsVisibleToModel: false);

var agent = chatClient.AsAIAgent(
    instructions: $"You are a helpful assistant.\n\n{codeactInstructions}",
    options: new ChatClientAgentOptions
    {
        Tools = [sendEmail, executeCode.AsAIFunction()],
    });
```

### 12.5 审批模式

```csharp
// 敏感工具触发代码执行审批
var sensitiveAction = new ApprovalRequiredAIFunction(
    AIFunctionFactory.Create(DeleteRecords, name: "delete_records"));

var codeact = new HyperlightCodeActProvider(new HyperlightCodeActProviderOptions
{
    Tools = [fetchDocs, sensitiveAction],  // sensitiveAction 触发审批
});
```

### 12.6 关键类型

| 类型 | 说明 |
|------|------|
| `HyperlightCodeActProvider` | `AIContextProvider` 实现，注入 `execute_code` 工具 |
| `HyperlightExecuteCodeFunction` | 独立的代码执行 AIFunction |
| `HyperlightCodeActProviderOptions` | 配置选项 |
| `CodeActApprovalMode` | 审批模式枚举 |
| `FileMount` | 文件挂载配置 |
| `AllowedDomain` | 网络允许域 |

### 12.7 NuGet 包

```
Microsoft.Agents.AI.Hyperlight  (可选包，net8.0+)
```

---

## 13. 可观测性与 OpenTelemetry

### 13.1 启用 OpenTelemetry

```csharp
using OpenTelemetry;

// 配置 OpenTelemetry
var tracerProvider = Sdk.CreateTracerProviderBuilder()
    .AddSource("Microsoft.Agents.AI")
    .AddConsoleExporter()
    .Build();

// 代理调用时自动记录追踪
AIAgent agent = chatClient.AsAIAgent(...);
var response = await agent.RunAsync("Hello"); // 自动记录 Span
```

### 13.2 使用 .NET Aspire Dashboard

通过 Aspire 仪表板可视化遥测数据：

```csharp
// 配置导出到 Aspire Dashboard
var tracerProvider = Sdk.CreateTracerProviderBuilder()
    .AddSource("Microsoft.Agents.AI")
    .AddOtlpExporter(options =>
    {
        options.Endpoint = new Uri("http://localhost:4317");
    })
    .Build();
```

### 13.3 代理元数据

通过 `AIAgentMetadata` 获取代理信息：

```csharp
var metadata = agent.GetService<AIAgentMetadata>();
// metadata.Name, metadata.Description, metadata.Tools, etc.
```

---

## 14. 安全与治理

### 14.1 FIDES — 提示注入防御

FIDES (Framework for Injection Defense and Enforcement of Safety) 是框架内置的提示注入防御系统：

**核心机制**：
- **上下文提供者模式**: 自动变量隐藏
- **内容标签**: 区分可信/不可信内容
- **策略中间件**: 注入检测和拦截

**配置方式**：

```csharp
AIAgent agent = chatClient.AsAIAgent(new ChatClientAgentOptions
{
    // FIDES 安全策略内置于框架
    // 自动检测和防御常见的提示注入模式
});
```

### 14.2 Purview — 数据治理

通过 Purview 集成实现数据保护和合规：

```csharp
using Microsoft.Agents.AI.Purview;

var purviewAgent = new PurviewAgent(innerAgent, purviewClient, new PurviewSettings
{
    Location = new PurviewAppLocation("TestApp", "Production"),
    EnableDLP = true  // 启用数据丢失防护
});

await purviewAgent.RunAsync("Sensitive data query...");
```

**关键概念**：
- `PolicyScope`: 策略适用范围
- `DlpAction`: 数据丢失防护动作
- `TokenInfo`: 令牌信息（过滤敏感数据）

### 14.3 框架安全提示

框架通过 `AIAgent` 类的 XML 文档提供安全指导：

1. **用户消息**: 被视为不可信输入，可能包含提示注入
2. **LLM 响应**: 被视为不可信输出，可能包含幻觉或恶意载荷
3. **系统消息**: 最高信任级别，必须由开发者控制，**绝不能包含用户输入**
4. **序列化会话**: 包含潜在敏感数据（PII），需安全存储

---

## 15. Memory 记忆系统

### 15.1 Memory 类型

| 类型 | 场景 | 实现方式 |
|------|------|---------|
| Session Memory | 会话内记忆 | `AIContextProvider` + `ProviderSessionState` |
| Persistent Memory | 跨会话记忆 | Session 序列化/反序列化 |
| User Memory | 用户级别记忆 | 数据库 + `AIContextProvider` |
| Foundry Memory | Foundry 集成 | `FoundryMemoryProvider` |
| Mem0 Memory | Mem0 记忆 | `Mem0Provider` |

### 15.2 自定义 Memory Provider

核心模式三项：

1. **ProvideAIContextAsync**: 运行前注入已知信息
2. **StoreAIContextAsync**: 运行后提取并保存新信息
3. **StateKeys**: 声明状态键

```csharp
public class UserMemoryProvider : AIContextProvider
{
    private readonly ProviderSessionState<UserProfile> _state;

    public override IReadOnlyList<string> StateKeys => [_state.StateKey];

    protected override async ValueTask<AIContext> ProvideAIContextAsync(
        InvokingContext context, CancellationToken ct)
    {
        var profile = _state.GetOrInitializeState(context.Session);
        return new AIContext
        {
            Instructions = $"User: {profile.Name}, {profile.Preferences}"
        };
    }

    protected override async ValueTask StoreAIContextAsync(
        InvokedContext context, CancellationToken ct)
    {
        // 从对话中提取新的用户信息并更新 State
    }
}
```

### 15.3 会话序列化与 Memory

Memory 状态会自动包含在会话序列化中：

```csharp
// 序列化会话（包含所有 Provider 状态）
JsonElement state = await agent.SerializeSessionAsync(session);

// 存储到数据库
await db.SaveAsync(sessionId, state);

// 后续恢复
JsonElement saved = await db.LoadAsync(sessionId);
AgentSession restored = await agent.DeserializeSessionAsync(saved);
```

### 15.4 Foundry Memory

```csharp
var memoryOptions = new FoundryMemoryProviderOptions
{
    MemoryStoreName = "my-memory-store"
};

var memory = new FoundryMemoryProvider(memoryOptions);
var agent = chatClient.AsAIAgent(new ChatClientAgentOptions
{
    AIContextProviders = [memory]
});
```

---

## 16. Agent Skills 技能系统

### 16.1 Skills 类型

| 类型 | 说明 |
|------|------|
| File-based Skills | 基于文件系统的技能（脚本执行） |
| Code-defined Skills | 通过 `AgentInlineSkill` 在代码中定义 |
| Class-based Skills | 继承 `AgentClassSkill` 的类 |
| Mixed Skills | 混合多种技能类型 |
| DI-backed Skills | 通过依赖注入注册的技能 |

### 16.2 File-based Skills

```csharp
var runner = new SubprocessScriptRunner();
var skills = AgentSkillsProvider.FromDirectory(
    "./skills",
    scriptRunner: runner);

// 将 Skills 绑定到代理
AIAgent agent = chatClient.AsAIAgent(
    tools: skills.GetAsTools());
```

### 16.3 Code-defined Skills

```csharp
var skill = new AgentInlineSkill(
    name: "DataProcessor",
    description: "Processes CSV data",
    resources: new Dictionary<string, string>
    {
        ["script.py"] = File.ReadAllText("./scripts/process.py")
    });

var skills = new AgentSkillsProvider([skill]);
```

### 16.4 Class-based Skills

```csharp
public class DataAnalysisSkill : AgentClassSkill
{
    public DataAnalysisSkill() : base("DataAnalysis") { }

    [SkillFunction("Analyze data for trends")]
    public string Analyze([SkillParameter("The data to analyze")] string data)
    {
        // 实现分析逻辑
        return "Analysis result";
    }
}

var skills = new AgentSkillsProvider([new DataAnalysisSkill()]);
```

### 16.5 DI-backed Skills

```csharp
services.AddSingleton<SubprocessScriptRunner>();
services.AddSingleton<AgentSkillsProvider>(sp =>
    AgentSkillsProvider.FromDirectory("./skills", sp.GetRequiredService<SubprocessScriptRunner>()));
```

---

## 17. 声明式代理 (Declarative Agents)

### 17.1 概述

声明式代理允许通过 YAML 配置定义代理，无需编写代理创建代码。适合快速原型和批量代理部署。

### 17.2 YAML 定义

```yaml
# agent-bot.yaml
name: CustomerSupportBot
instructions: "You are a helpful customer support agent."
model: gpt-5.4-mini
tools:
  - fetch_knowledge_base
  - create_ticket
```

### 17.3 使用声明式代理

```csharp
// 从 YAML 加载
var factory = new PromptAgentFactory("agent-bot.yaml");
AIAgent agent = factory.CreateAgent();

// 或通过声明式聊天客户端
var chatClient = new DeclarativeChatClient("agent-bot.yaml");
```

---

## 18. 评估 (Evaluation)

### 18.1 概述

框架集成了评估能力，支持：
- **简单评估**: 对代理响应进行人工/自动评分
- **预期输出评估**: 验证输出是否符合预期
- **多模态评估**: 支持图像等多模态输入评估
- **自定义评估**: 使用自定义评估逻辑

### 18.2 Foundry Evals 集成

```csharp
using Microsoft.Agents.AI.Foundry.Evaluation;

var evals = new FoundryEvals();

// 评估代理
var result = await evals.EvaluateAsync(agent, testCases);
Console.WriteLine($"Pass rate: {result.PassRate}");
```

### 18.3 代码示例

```csharp
var evaluator = new SimpleEvaluator();

var testCases = new List<TestCase>
{
    new("What is the capital of France?") { Expected = "Paris" },
    new("What is 2 + 2?") { Expected = "4" },
};

var results = await evaluator.EvaluateAsync(agent, testCases);
foreach (var r in results)
{
    Console.WriteLine($"Q: {r.Question}, Score: {r.Score}");
}
```

---

## 19. 完整 NuGet 包索引

| Package | 用途 | 稳定性 |
|---------|------|--------|
| `Microsoft.Agents.AI.Abstractions` | 核心抽象 | 稳定 |
| `Microsoft.Agents.AI` | 基础库 (Builder, Extensions) | 稳定 |
| `Microsoft.Agents.AI.Workflows` | 工作流引擎 | 实验性 |
| `Microsoft.Agents.AI.Workflows.Declarative` | 声明式工作流 (YAML) | 实验性 |
| `Microsoft.Agents.AI.DurableTask` | 持久化代理核心 | 预览 |
| `Microsoft.Agents.AI.Hosting` | 通用托管基础设施 | 预览 |
| `Microsoft.Agents.AI.Hosting.A2A` | A2A 协议托管 | 预览 |
| `Microsoft.Agents.AI.Hosting.AzureFunctions` | Azure Functions 托管 | 预览 |
| `Microsoft.Agents.AI.A2A` | A2A 通信协议 | 预览 |
| `Microsoft.Agents.AI.AGUI` | AGUI 前端通信 | 预览 |
| `Microsoft.Agents.AI.Hosting.OpenAI` | OpenAI Compatible API Hosting | 实验性 |
| `Microsoft.Agents.AI.Foundry` | Azure AI Foundry 集成 | 预览 |
| `Microsoft.Agents.AI.Foundry.Hosting` | Foundry 托管扩展 | 预览 |
| `Microsoft.Agents.AI.Declarative` | 声明式代理 (YAML) | 实验性 |
| `Microsoft.Agents.AI.Hyperlight` | CodeAct 代码执行 | 实验性 |
| `Microsoft.Agents.AI.Mem0` | Mem0 记忆 | 实验性 |
| `Microsoft.Agents.AI.Purview` | Microsoft Purview 数据治理 | 预览 |
| `Microsoft.Agents.AI.CosmosNoSql` | Cosmos DB 持久化 | 预览 |
| `Microsoft.Agents.AI.DevUI` | 开发调试 UI | 实验性 |
| `Microsoft.Agents.AI.GitHub.Copilot` | GitHub Copilot 集成 | 预览 |
| `Microsoft.Agents.AI.CopilotStudio` | Copilot Studio 集成 | 预览 |
| `Microsoft.Agents.AI.Anthropic` | Anthropic 后端支持 | 预览 |

---

## 20. 环境配置与开发环境搭建

### 20.1 环境变量

| 变量 | 说明 | 示例 |
|------|------|------|
| `AZURE_OPENAI_ENDPOINT` | Azure OpenAI 端点 | `https://my-resource.openai.azure.com/` |
| `AZURE_OPENAI_DEPLOYMENT_NAME` | 部署名称 | `gpt-5.4-mini` |
| `AZURE_AI_PROJECT_ENDPOINT` | AI Project 端点 | `https://my-project.azure.com/` |
| `AZURE_AI_MODEL_DEPLOYMENT_NAME` | AI Project 模型部署名称 | `gpt-5.4-mini` |
| `AZURE_OPENAI_API_KEY` | API Key（备选认证） | `sk-xxx...` |

### 20.2 身份认证

推荐用于生产的 Azure RBAC 认证：

```csharp
// 推荐：特定凭据
var credential = new ManagedIdentityCredential();

// 开发：Azure CLI
var credential = new AzureCliCredential();

// 开发：默认凭据链（方便但有延迟风险）
var credential = new DefaultAzureCredential();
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
2. 配置天 Azure OpenAI 资源
3. 创建 Console App: dotnet new console
4. 添加包: dotnet add package Microsoft.Agents.AI
            dotnet add package Azure.AI.OpenAI
            dotnet add package Azure.Identity
5. 设置环境变量:
   $env:AZURE_OPENAI_ENDPOINT = "..."
   $env:AZURE_OPENAI_DEPLOYMENT_NAME = "gpt-5.4-mini"
6. 编写代码 → dotnet run
```

### 20.6 从 Semantic Kernel 迁移

关键映射表：

| Semantic Kernel | Agent Framework |
|----------------|-----------------|
| `ChatCompletionAgent` | `ChatClientAgent` |
| `AgentGroupChat` | `GroupChatWorkflowBuilder` |
| `SequentialSelectionStrategy` | `AgentWorkflowBuilder.BuildSequential()` |
| `KernelPlugin` | `AIFunctionFactory.Create()` + `Tools` |
| `ChatHistory` | `AgentSession` + Chat History |

---

## 附录

### A. 官方资源

- **官方文档**: https://learn.microsoft.com/agent-framework/
- **GitHub**: https://github.com/microsoft/agent-framework
- **架构决策记录**: `docs/decisions/`
- **设计文档**: `docs/design/`

### B. 示例导航

| 场景 | 目录 |
|------|------|
| 快速入门 | `dotnet/samples/01-get-started/` |
| 代理进阶 | `dotnet/samples/02-agents/Agents/` |
| Provider 示例 | `dotnet/samples/02-agents/AgentProviders/` |
| Foundry 集成 | `dotnet/samples/02-agents/AgentsWithFoundry/` |
| 工作流入门 | `dotnet/samples/03-workflows/_StartHere/` |
| 工作流模式 | `dotnet/samples/03-workflows/` |
| 持久化代理 | `dotnet/samples/04-hosting/DurableAgents/` |
| 端到端场景 | `dotnet/samples/05-end-to-end/` |

### C. 常见惯用语

```csharp
// 创建代理的标准方式
chatClient.AsAIAgent(instructions: "...", name: "...", tools: [...]);

// 使用 ChatClientAgentOptions 精细配置
chatClient.AsAIAgent(new ChatClientAgentOptions { ... });

// 绑定 Executor
agent.BindAsExecutor(new AIAgentHostOptions { ForwardIncomingMessages = true });

// 绑定函数为 Executor
myFunc.BindAsExecutor("MyExecutor");

// 使用 DI 创建代理
services.AddAIAgent(builder => builder.FromChatClient(client).WithName("..."));
```

---

> **文档版本**: 基于 Microsoft Agent Framework 代码仓库 v0.x (2026-05)  
> **维护说明**: 本指南基于项目源码、架构决策记录和官方示例编写，框架 API 仍处于预览/实验性阶段，具体 API 可能有所调整，请参考最新的官方文档。
# Microsoft Agent Framework - 项目概述与核心架�?
> 基于 Microsoft Agent Framework 项目源码、设计决策文档和官方示例�?
> 原始完整文档: [README.md](../README.md)
> 索引: [INDEX.md](./INDEX.md)

---

## 1. 项目概述

### 1.1 什么是 Microsoft Agent Framework

Microsoft Agent Framework 是一个用于构建、编排和部署 AI 代理的开源框架。它�?.NET 开发者提供了一套完整的工具和抽象，支持从简单的单代理应用到复杂的企业级多代理工作流�?
### 1.2 核心特�?
| 特�?| 说明 |
|------|------|
| **�?Provider 支持** | Azure OpenAI、OpenAI、Anthropic、Google Gemini、Ollama、ONNX、GitHub Copilot �?|
| **会话管理** | 自动维护对话历史，支持序列化/反序列化 |
| **工作流编�?* | Sequential、Concurrent、Handoff、GroupChat 等多种编排模�?|
| **持久化代�?* | 基于 Durable Task 框架，支持进程重启后恢复 |
| **人机协同 (HITL)** | 函数调用审批、工具审批、工作流暂停�?|
| **结构化输�?* | 支持 JSON Schema 输出格式 |
| **代理间通信** | A2A 协议实现代理间通信 |
| **前端通信** | AGUI 协议实现与前�?UI 的实时通信 |
| **可观测�?* | OpenTelemetry 集成，支持分布式追踪 |
| **安全防护** | FIDES 提示注入防御、Purview 数据治理 |
| **CodeAct** | 沙箱化代码执行（Hyperlight 后端�?|

### 1.3 项目目录结构

```
agent-framework/
├── dotnet/                          # .NET 实现
�?  ├── src/                         # 核心源代�?�?  �?  ├── Microsoft.Agents.AI.Abstractions/  # 核心抽象
�?  �?  ├── Microsoft.Agents.AI/               # 基础�?�?  �?  ├── Microsoft.Agents.AI.Workflows/     # 工作流引�?�?  �?  ├── Microsoft.Agents.AI.DurableTask/   # 持久化代�?�?  �?  ├── Microsoft.Agents.AI.Foundry/       # Foundry 集成
�?  �?  ├── Microsoft.Agents.AI.A2A/           # A2A 协议
�?  �?  ├── Microsoft.Agents.AI.AGUI/          # AGUI 协议
�?  �?  ├── Microsoft.Agents.AI.Hosting/       # 托管基础设施
�?  �?  ├── Microsoft.Agents.AI.Hosting.A2A/   # A2A 托管
�?  �?  ├── Microsoft.Agents.AI.Hosting.AzureFunctions/  # Azure Functions 托管
�?  �?  ├── Microsoft.Agents.AI.Hyperlight/    # CodeAct 沙箱
�?  �?  ├── Microsoft.Agents.AI.Mem0/          # Mem0 记忆
�?  �?  ├── Microsoft.Agents.AI.Purview/       # 数据治理
�?  �?  └── Microsoft.Agents.AI.DevUI/         # 调试 UI
�?  └── samples/                     # 示例代码
�?      ├── 01-get-started/          # 入门示例
�?      ├── 02-agents/               # 代理概念深入
�?      ├── 03-workflows/            # 工作流模�?�?      ├── 04-hosting/              # 部署示例
�?      └── 05-end-to-end/           # 端到端场�?├── docs/                            # 文档
�?  ├── decisions/                   # 架构决策记录 (ADR)
�?  ├── features/                    # 特性文�?�?  ├── specs/                       # 规范文档
�?  └── FAQS.md                      # 常见问题
└── python/                          # Python 实现
```

---

## 2. 核心架构

### 2.1 架构层次

```
┌─────────────────────────────────────────────────────�?�?  托管�?(Hosting)                                    �?�?  Azure Functions / Console App / ASP.NET Core        �?├─────────────────────────────────────────────────────�?�?  通信协议�?                                         �?�?  A2A (Agent-to-Agent) / AGUI (Agent-to-UI)           �?├─────────────────────────────────────────────────────�?�?  工作流层 (Workflows)                                �?�?  Sequential / Concurrent / Handoff / GroupChat       �?├─────────────────────────────────────────────────────�?�?  代理增强�?                                         �?�?  Middleware / ContextProvider / Skills / Tools       �?├─────────────────────────────────────────────────────�?�?  核心代理抽象 (AIAgent)                              �?�?  Run / Stream / Session / Serialize                  �?├─────────────────────────────────────────────────────�?�?  后端提供�?(Provider)                               �?�?  Azure OpenAI / OpenAI / Anthropic / Gemini / ONNX   �?└─────────────────────────────────────────────────────�?```

### 2.2 AIAgent 核心抽象�?
`AIAgent` 是所有代理的基类，定义了核心接口（位�?`Microsoft.Agents.AI.Abstractions`）：

```csharp
public abstract partial class AIAgent
{
    // 标识与元数据
    public string Id { get; }                          // 唯一标识�?    public virtual string? Name { get; }               // 人类可读的名�?    public virtual string? Description { get; }        // 代理用途描�?    public static AgentRunContext? CurrentRunContext { get; } // 当前运行上下�?
    // 会话管理
    public ValueTask<AgentSession> CreateSessionAsync(...);          // 创建新会�?    public ValueTask<JsonElement> SerializeSessionAsync(...);        // 序列化会话状�?    public ValueTask<AgentSession> DeserializeSessionAsync(...);     // 反序列化会话

    // 运行方法（非流式�?    public Task<AgentResponse> RunAsync(string message, ...);
    public Task<AgentResponse> RunAsync(ChatMessage message, ...);
    public Task<AgentResponse> RunAsync(IEnumerable<ChatMessage> messages, ...);

    // 运行方法（流式）
    public IAsyncEnumerable<AgentResponseUpdate> RunStreamingAsync(string message, ...);
    public IAsyncEnumerable<AgentResponseUpdate> RunStreamingAsync(ChatMessage message, ...);
    public IAsyncEnumerable<AgentResponseUpdate> RunStreamingAsync(IEnumerable<ChatMessage> messages, ...);

    // 服务获取
    public virtual object? GetService(Type serviceType, object? serviceKey = null);
    public TService? GetService<TService>(object? serviceKey = null);

    // 子类必须实现的抽象方�?    protected abstract ValueTask<AgentSession> CreateSessionCoreAsync(...);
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
| `AgentSession` | 会话对象，维护对话历史与状�?|
| `AgentRunOptions` | 运行配置（工具列表、结构化输出等） |
| `AgentRunContext` | 运行时上下文（静�?AsyncLocal 传递） |
| `AgentResponse` | 非流式运行结�?|
| `AgentResponse<T>` | 泛型结构化输出结�?|
| `AgentResponseUpdate` | 流式运行中的增量更新 |
| `AIContextProvider` | 上下文提供者，注入指令/工具/资源 |
| `AIContext` | 聚合的上下文信息 |
| `ChatHistoryProvider` | 对话历史存储抽象 |

### 2.4 核心 NuGet 包依赖关�?
```
Microsoft.Agents.AI.Abstractions     �?核心抽象（无重量级依赖）
         �?         ├── Microsoft.Agents.AI     �?基础库（AIAgentBuilder, AgentExtensions�?         ├── Microsoft.Agents.AI.Workflows  �?工作流系�?         ├── Microsoft.Agents.AI.DurableTask �?持久化代�?         ├── Microsoft.Agents.AI.Foundry     �?Foundry 集成
         ├── Microsoft.Agents.AI.A2A         �?A2A 通信
         ├── Microsoft.Agents.AI.AGUI        �?AGUI 通信
         └── ...更多扩展�?```

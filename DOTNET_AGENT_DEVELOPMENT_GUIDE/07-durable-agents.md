# Microsoft Agent Framework - Durable Agents 持久化代�?
> 原始完整文档: [README.md](../README.md)
> 上一�? [06-workflows.md](./06-workflows.md)
> 下一�? [08-hosting.md](./08-hosting.md)

---

## 8. Durable Agents 持久化代�?
### 8.1 概述

| 特�?| 普通代�?| 持久化代�?|
|------|---------|-----------|
| 对话历史 | 仅内�?| 持久化存�?|
| 崩溃恢复 | 状态丢�?| 自动恢复 |
| 多实例扩�?| 不支�?| 任意 Worker 可恢�?|
| 多代理编�?| 手动协调 | 确定性、支持检查点 |
| Human-in-the-loop | 进程必须存活 | 可等待数�?周零计算 |

### 8.2 架构

```
Client �?DurableAIAgentProxy �?DurableTaskClient (Signal) �?AgentEntity �?WrappedAIAgent
                                              �?Poll                     �?                                         Checkpoint               Persist State
```

关键类型�?
| 类型 | 用�?|
|------|------|
| `DurableAIAgent` | 编排内使用的代理（调用通过实体 API 进行检查点�?|
| `DurableAIAgentProxy` | 编排外使用的代理（通过 HTTP/console 调用�?|
| `AgentEntity` | 承载真实代理�?TaskEntity |
| `DurableAgentSession` | 携带 AgentSessionId 的会�?|

### 8.3 NuGet �?
| Package | Purpose |
|---------|---------|
| `Microsoft.Agents.AI.DurableTask` | 核心持久化类�?|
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

// 自动生成端点�?//   POST /api/agents/{agentName}/run
//   支持 thread_id 参数�?x-ms-thread-id 响应�?//   支持 fire-and-forget: x-ms-wait-for-response: false �?HTTP 202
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

### 8.6 确定性的多代理编�?
在编排函数中使用持久化代理：

```csharp
static async Task<string> WritingOrchestration(TaskOrchestrationContext context)
{
    DurableAIAgent writer = context.GetAgent("WriterAgent");
    AgentSession session = await writer.CreateSessionAsync();

    // 第一次调�?    AgentResponse<TextResponse> draft = await writer.RunAsync<TextResponse>(
        message: "Write a concise inspirational sentence about learning.",
        session: session);

    // 第二次调�?�?代理能看到完整对话历�?    AgentResponse<TextResponse> refined = await writer.RunAsync<TextResponse>(
        message: $"Improve this: {draft.Result.Text}",
        session: session);

    return refined.Result.Text;
}
```

### 8.7 编排模式

| 模式 | 描述 |
|------|------|
| Sequential (Chaining) | 代理按顺序调用，传递输�?|
| Parallel (Fan-out/Fan-in) | 多个代理并发运行，聚合结�?|
| Conditional | 基于结构化输出分�?|
| Human-in-the-Loop | 暂停等待外部事件（审批、反馈），支持超�?|

### 8.8 可靠�?Streaming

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

会话�?TTL 后自动清理�

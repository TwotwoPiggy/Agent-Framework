# Microsoft Agent Framework - Workflow 工作流系�?
> 原始完整文档: [README.md](../README.md)
> 上一�? [05-agent-building.md](./05-agent-building.md)
> 下一�? [07-durable-agents.md](./07-durable-agents.md)

---

## 7. Workflow 工作流系�?
### 7.1 核心概念

| 概念 | 说明 |
|------|------|
| `Workflow` | 工作流拓扑定�?|
| `Executor` | 工作流的执行单元（处理输入，产生输出�?|
| `Edge` | Executor 之间的数据流连接 |
| `WorkflowBuilder` | 工作流构建器 |
| `InProcessExecution` | 进程内工作流执行引擎 |
| `EdgeKind` | 边类型：`Direct` / `FanOut` / `FanIn` |
| `TurnToken` | 触发 Agent 执行的信�?|
| `WorkflowEvent` | 工作流运行时事件 |

### 7.2 基本用法

```csharp
// 创建 Executor
var exec1 = new MyExecutor1();
var exec2 = new MyExecutor2();

// 构建工作�?var workflow = new WorkflowBuilder(exec1)     // 起始 Executor
    .AddEdge(exec1, exec2)                    // 连接：exec1 �?exec2
    .WithOutputFrom(exec2)                    // 输出来自 exec2
    .Build();

// 运行
await using Run run = await InProcessExecution.RunAsync(workflow, inputData);
```

### 7.3 Streaming 工作�?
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

### 7.4 Agents in Workflow �?代理作为 Executor

AIAgent 可以直接绑定�?Workflow Executor�?
```csharp
// 创建代理并转换为 Executor
AIAgent frenchAgent = GetTranslationAgent("French", chatClient);

// 构建工作�?var workflow = new WorkflowBuilder(frenchAgent)
    .AddEdge(frenchAgent, spanishAgent)
    .AddEdge(spanishAgent, englishAgent)
    .Build();

// 运行时需要发�?TurnToken 触发代理
await using StreamingRun run = await InProcessExecution.RunStreamingAsync(workflow, messages);
await run.TrySendMessageAsync(new TurnToken(emitEvents: true));
```

### 7.5 预构建工作流模式

`AgentWorkflowBuilder` 提供了四种预构建模式�?
#### Sequential（顺序链式）

```csharp
var workflow = AgentWorkflowBuilder.BuildSequential(
    agents: [agent1, agent2, agent3]);
```

#### Concurrent（并发汇聚）

```csharp
var workflow = AgentWorkflowBuilder.BuildConcurrent(
    agents: [physicist, chemist],
    aggregator: results => /* 合并多个代理的输�?*/);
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

### 7.6 EdgeKind �?边的类型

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

### 7.7 Executor 开�?
自定�?Executor 继承 `Executor<TInput, TOutput>`�?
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

无输出类型的 Executor�?
```csharp
internal sealed class MyExecutor : Executor<string>
{
    public MyExecutor() : base("MyExecutor") { }

    public override async ValueTask HandleAsync(
        string message, IWorkflowContext context, CancellationToken ct)
    {
        // 处理消息，可能通过 context.SendMessageAsync() 发送消�?    }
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

// 像普通代理一样交�?await foreach (var update in agent.RunStreamingAsync("Hello", session))
{
    Console.Write(update.Text);
}
```

> **注意**: 可复用的 Stateful Executor 需要实�?`IResettableExecutor` 以支持多次工作流运行�?
### 7.11 声明式工作流 (YAML-based)

通过 YAML 文件定义工作流拓扑，框架自动解析�?
```csharp
// CustomerSupport.yaml 定义工作流：
// SelfServiceAgent �?TicketingAgent �?TicketRoutingAgent
//   �?WindowsSupportAgent �?TicketResolutionAgent �?TicketEscalationAgent

WorkflowFactory factory = new("CustomerSupport.yaml", foundryEndpoint)
{
    Functions = [AIFunctionFactory.Create(plugin.CreateTicket)]
};
Workflow workflow = factory.CreateWorkflow();
```

声明式工作流支持�?- **StructuredInputs**: 定义代理的结构化输入参数
- **TextOptions**: JSON Schema 输出格式定义
- **工具绑定**: 每个代理独立绑定函数工具
- **条件�?*: 基于结构化输出的条件路由

### 7.12 Checkpoint（检查点�?
工作流支持检查点和恢复，适用于长期运行或需要暂停的场景�?
```csharp
// 获取工作流检查点
CheckpointInfo checkpoint = await run.GetCheckpointAsync();

// 保存检查点
await checkpointManager.SaveAsync(checkpoint);

// 后续恢复
await checkpointManager.ResumeAsync(savedCheckpoint);
```

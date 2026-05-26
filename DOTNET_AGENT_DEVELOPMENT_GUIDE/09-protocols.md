# Microsoft Agent Framework - A2A �?AGUI 通信协议

> 原始完整文档: [README.md](../README.md)
> 上一�? [08-hosting.md](./08-hosting.md)
> 下一�? [10-codeact.md](./10-codeact.md)

---

## 10. A2A 代理间通信协议

### 10.1 概述

A2A (Agent-to-Agent) 协议实现代理之间的通信，一个代理可以作为服务端暴露，另一个作为客户端调用�?
### 10.2 A2A Server

```csharp
// 暴露代理�?A2A 服务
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

// 如同本地代理一样使�?var response = await remoteAgent.RunAsync("What's the weather?");
```

### 10.4 高级 A2A 功能

- **协议选择**: HTTP/JSON、gRPC 等多协议
- **流重�?*: 流的断线重连
- **轮询模式**: 长任务完成轮�?
---

## 11. AGUI 前端通信协议

### 11.1 概述

AGUI 协议实现代理与前�?UI 的实时通信，支持事件流、前端工具、状态管理等�?
### 11.2 基础架构

```
┌─────────�?   SSE/WebSocket    ┌─────────�?�?Client  │◄──────────────────►│ Server  �?�?(UI)    �?  AGUI Protocol    �?(Agent) �?└─────────�?                    └─────────�?```

### 11.3 Server �?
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

### 11.4 Client �?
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
| `RunStartedEvent` | 运行开�?|
| `RunFinishedEvent` | 运行结束 |
| `TextMessageStartEvent` | 文本消息开�?|
| `TextMessageContentEvent` | 文本增量 |
| `TextMessageEndEvent` | 文本消息结束 |
| `ToolCallStartEvent` | 工具调用开�?|
| `ToolCallArgsEvent` | 工具参数 |
| `ToolCallEndEvent` | 工具调用结束 |
| `ToolCallResultEvent` | 工具结果 |
| `StateSnapshotEvent` | 状态快�?|
| `StateDeltaEvent` | 状态增�?|
| `ReasoningStartEvent` | 推理开�?|
| `ReasoningEndEvent` | 推理结束 |
| `RunErrorEvent` | 运行错误 |

### 11.6 高级场景

- **Backend Tools**: 服务端工具调�?- **Frontend Tools**: 客户端工具交�?- **Human-in-the-Loop**: 人工审批工作�?- **State Management**: 客户�?服务端共享状�

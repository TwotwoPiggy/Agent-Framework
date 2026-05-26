# Microsoft Agent Framework - 托管与部�?
> 原始完整文档: [README.md](../README.md)
> 上一�? [07-durable-agents.md](./07-durable-agents.md)
> 下一�? [09-protocols.md](./09-protocols.md)

---

## 9. 托管与部�?
### 9.1 托管模型概览

| 托管方式 | 场景 | �?|
|---------|------|-----|
| Azure Functions | 无服务器生产部署 | `Microsoft.Agents.AI.Hosting.AzureFunctions` |
| Console App + DTS | 本地开发、持久化控制�?| `Microsoft.Agents.AI.DurableTask` |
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

### 9.3 DevUI �?开发调�?UI

`DevUI` 提供了一个可视化的开发调试界面，可在 Aspire 集成中使用：

```csharp
var builder = DistributedApplication.CreateBuilder(args);

builder.AddAgent(agent, "MyAgent")
    .WithDevUI();  // 启用调试 UI

// DevUI 可视化代理实体和工作流拓�?```

### 9.4 M365 Agent 集成

创建可部署到 M365 的代理：

```csharp
using Microsoft.Agents.AI;
using Microsoft.Extensions.Hosting;

var builder = AFAgentApplication.CreateBuilder(args);

AFAgentApplication app = builder.Build();
app.Run();
```

需�?`appManifest/manifest.json` 定义代理清单�

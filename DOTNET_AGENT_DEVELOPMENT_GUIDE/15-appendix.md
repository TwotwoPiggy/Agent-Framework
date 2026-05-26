# Microsoft Agent Framework - 附录

> 原始完整文档: [README.md](../README.md)
> 上一�? [14-packages-and-environment.md](./14-packages-and-environment.md)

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
| 快速入�?| `dotnet/samples/01-get-started/` |
| 代理进阶 | `dotnet/samples/02-agents/Agents/` |
| Provider 示例 | `dotnet/samples/02-agents/AgentProviders/` |
| Foundry 集成 | `dotnet/samples/02-agents/AgentsWithFoundry/` |
| 工作流入�?| `dotnet/samples/03-workflows/_StartHere/` |
| 工作流模�?| `dotnet/samples/03-workflows/` |
| 持久化代�?| `dotnet/samples/04-hosting/DurableAgents/` |
| 端到端场�?| `dotnet/samples/05-end-to-end/` |

### C. 常见惯用�?
```csharp
// 创建代理的标准方�?chatClient.AsAIAgent(instructions: "...", name: "...", tools: [...]);

// 使用 ChatClientAgentOptions 精细配置
chatClient.AsAIAgent(new ChatClientAgentOptions { ... });

// 绑定 Executor
agent.BindAsExecutor(new AIAgentHostOptions { ForwardIncomingMessages = true });

// 绑定函数�?Executor
myFunc.BindAsExecutor("MyExecutor");

// 使用 DI 创建代理
services.AddAIAgent(builder => builder.FromChatClient(client).WithName("..."));
```

---

> **文档版本**: 基于 Microsoft Agent Framework 代码仓库 v0.x (2026-05)  
> **维护说明**: 本指南基于项目源码、架构决策记录和官方示例编写，框�?API 仍处于预�?实验性阶段，具体 API 可能有所调整，请参考最新的官方文档�

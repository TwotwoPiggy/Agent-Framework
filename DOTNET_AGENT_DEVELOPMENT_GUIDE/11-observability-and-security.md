# Microsoft Agent Framework - 可观测性与安全治理

> 原始完整文档: [README.md](../README.md)
> 上一�? [10-codeact.md](./10-codeact.md)
> 下一�? [12-memory-and-skills.md](./12-memory-and-skills.md)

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

// 代理调用时自动记录追�?AIAgent agent = chatClient.AsAIAgent(...);
var response = await agent.RunAsync("Hello"); // 自动记录 Span
```

### 13.2 使用 .NET Aspire Dashboard

通过 Aspire 仪表板可视化遥测数据�?
```csharp
// 配置导出�?Aspire Dashboard
var tracerProvider = Sdk.CreateTracerProviderBuilder()
    .AddSource("Microsoft.Agents.AI")
    .AddOtlpExporter(options =>
    {
        options.Endpoint = new Uri("http://localhost:4317");
    })
    .Build();
```

### 13.3 代理元数�?
通过 `AIAgentMetadata` 获取代理信息�?
```csharp
var metadata = agent.GetService<AIAgentMetadata>();
// metadata.Name, metadata.Description, metadata.Tools, etc.
```

---

## 14. 安全与治�?
### 14.1 FIDES �?提示注入防御

FIDES (Framework for Injection Defense and Enforcement of Safety) 是框架内置的提示注入防御系统�?
**核心机制**�?- **上下文提供者模�?*: 自动变量隐藏
- **内容标签**: 区分可信/不可信内�?- **策略中间�?*: 注入检测和拦截

**配置方式**�?
```csharp
AIAgent agent = chatClient.AsAIAgent(new ChatClientAgentOptions
{
    // FIDES 安全策略内置于框�?    // 自动检测和防御常见的提示注入模�?});
```

### 14.2 Purview �?数据治理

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

**关键概念**�?- `PolicyScope`: 策略适用范围
- `DlpAction`: 数据丢失防护动作
- `TokenInfo`: 令牌信息（过滤敏感数据）

### 14.3 框架安全提示

框架通过 `AIAgent` 类的 XML 文档提供安全指导�?
1. **用户消息**: 被视为不可信输入，可能包含提示注�?2. **LLM 响应**: 被视为不可信输出，可能包含幻觉或恶意载荷
3. **系统消息**: 最高信任级别，必须由开发者控制，**绝不能包含用户输�?*
4. **序列化会�?*: 包含潜在敏感数据（PII），需安全存储

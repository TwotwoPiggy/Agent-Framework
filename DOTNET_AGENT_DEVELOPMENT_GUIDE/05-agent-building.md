# Microsoft Agent Framework - Agent 构建与扩�?
> 原始完整文档: [README.md](../README.md)
> 上一�? [04-providers.md](./04-providers.md)
> 下一�? [06-workflows.md](./06-workflows.md)

---

## 6. Agent 构建与扩�?
### 6.1 AIAgentBuilder �?管道构建

`AIAgentBuilder` 允许构建代理管道，在�?后处理链中插入中间件�?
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

### 6.2 中间�?(Middleware)

通过 `AIAgentBuilder.Use()` 添加中间件处理逻辑�?
```csharp
var agent = new AIAgentBuilder(baseAgent)
    .Use(runFunc: async (messages, session, options, innerAgent, ct) =>
    {
        // 修改消息、记录日志等
        var response = await innerAgent.RunAsync(messages, session, options, ct);
        // 修改响应�?        return response;
    })
    .Build();
```

### 6.3 结构化输�?(Structured Output)

框架支持通过 `RunAsync<T>()` �?`ResponseFormat` 获取结构化输出：

```csharp
// 方式一：泛�?RunAsync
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
// 方式一：静态方�?+ AIFunctionFactory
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

// 注册到代�?AIAgent agent = chatClient.AsAIAgent(
    tools: [weatherTool, tool]);
```

### 6.5 函数工具审批 (Tool Approval)

使用 `ApprovalRequiredAIFunction` 包装需要审批的工具�?
```csharp
var sensitiveTool = new ApprovalRequiredAIFunction(
    AIFunctionFactory.Create(DeleteRecords, name: "delete_records"));

AIAgent agent = chatClient.AsAIAgent(
    tools: [sensitiveTool]);
// 代理调用此工具前需要用户审�?```

### 6.6 代理作为 Function Tool

一个代理可以被包装为另一个代理的工具�?
```csharp
// 子代理作为工�?AIAgent translateAgent = ...;
AIFunction translateTool = translateAgent.AsAIFunction(
    "translate", "Translates text to target language");

// 主代理使用子代理
AIAgent mainAgent = chatClient.AsAIAgent(
    tools: [translateTool]);
```

### 6.7 代理作为 MCP Tool

通过 MCP (Model Context Protocol) 暴露代理�?
```csharp
// �?MCP Server 方式暴露代理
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

### 6.9 对话历史持久�?
支持自定�?ChatHistoryProvider�?
```csharp
// 自定义存�?var cosmosProvider = new CosmosChatHistoryProvider(connectionString, dbName);

AIAgent agent = chatClient.AsAIAgent(new ChatClientAgentOptions
{
    ChatHistoryProvider = cosmosProvider
});
```

### 6.10 对话压缩 (Chat Reduction / Compaction)

自动压缩对话历史以适应 token 限制�?
```csharp
// 通过配置启用压缩策略
var agent = chatClient.AsAIAgent(new ChatClientAgentOptions
{
    CompactionStrategy = new SummarizeCompactionStrategy(chatClient)
});
```

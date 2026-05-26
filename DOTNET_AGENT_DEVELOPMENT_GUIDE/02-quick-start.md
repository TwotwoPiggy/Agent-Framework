# Microsoft Agent Framework - 快速开�?
> 原始完整文档: [README.md](../README.md)
> 上一�? [01-overview-and-architecture.md](./01-overview-and-architecture.md)
> 下一�? [03-core-concepts.md](./03-core-concepts.md)

---

## 3. 快速开�?
### 3.1 Hello Agent �?第一个代�?
最简示例：创建代理并发送消息�?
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

// 非流式调�?Console.WriteLine(await agent.RunAsync("Tell me a joke about a pirate."));

// 流式调用
await foreach (var update in agent.RunStreamingAsync("Tell me a joke about a pirate."))
{
    Console.WriteLine(update);
}
```

> **环境变量要求**: `AZURE_OPENAI_ENDPOINT` �?Azure OpenAI 服务端点地址�?
### 3.2 添加工具 (Function Tools)

使用 `AIFunctionFactory.Create()` 创建工具函数，通过 `AsAIAgent()` �?`tools` 参数注入�?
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

// 创建会话，后续调用在同一会话上进�?AgentSession session = await agent.CreateSessionAsync();

Console.WriteLine(await agent.RunAsync("Tell me a joke about a pirate.", session));
Console.WriteLine(await agent.RunAsync("Now add some emojis to the joke.", session));

// 流式多轮
session = await agent.CreateSessionAsync();
await foreach (var update in agent.RunStreamingAsync("Tell me a joke.", session))
    Console.WriteLine(update);
await foreach (var update in agent.RunStreamingAsync("Make it funnier.", session))
    Console.WriteLine(update);
```

### 3.4 自定�?Memory 组件

通过实现 `AIContextProvider` 创建记忆组件，并将会话序列化以实现持久化�?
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

// 序列化会话以持久化记�?JsonElement sessionJson = await agent.SerializeSessionAsync(session);

// 后续反序列化恢复
var restoredSession = await agent.DeserializeSessionAsync(sessionJson);
Console.WriteLine(await agent.RunAsync("What is my name?", restoredSession));
```

自定�?Provider 的核心模式：

```csharp
internal sealed class UserInfoMemory : AIContextProvider
{
    private readonly ProviderSessionState<UserInfo> _sessionState;

    public override IReadOnlyList<string> StateKeys => [ _sessionState.StateKey ];

    // 每次代理运行前，注入指令上下�?    protected override ValueTask<AIContext> ProvideAIContextAsync(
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

    // 每次代理运行后，从消息中提取信息并存�?    protected override async ValueTask StoreAIContextAsync(
        InvokedContext context, CancellationToken ct)
    {
        // 分析消息、提取信息、保存到 Session State
    }
}
```

### 3.5 第一�?Workflow

Executor 是工作流的基本执行单元，Edge 定义连接关系�?
```csharp
using Microsoft.Agents.AI.Workflows;

// 创建 Executor（数�?�?大写�?Func<string, string> uppercaseFunc = s => s.ToUpperInvariant();
var uppercase = uppercaseFunc.BindAsExecutor("UppercaseExecutor");

// 自定�?Executor（大�?�?反转�?var reverse = new ReverseTextExecutor();

// 构建工作流：uppercase �?reverse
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

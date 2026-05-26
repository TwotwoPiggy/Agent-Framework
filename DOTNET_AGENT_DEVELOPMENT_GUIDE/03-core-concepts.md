# Microsoft Agent Framework - 核心概念深入解析

> 原始完整文档: [README.md](../README.md)
> 上一�? [02-quick-start.md](./02-quick-start.md)
> 下一�? [04-providers.md](./04-providers.md)

---

## 4. 核心概念深入解析

### 4.1 AgentSession �?会话管理

`AgentSession` 是会话的核心抽象，维护：
- 对话历史 (Chat History)
- 状态包 (StateBag) �?用于 Provider 存储状�?- 会话元数�?
```csharp
// 创建新会�?AgentSession session = await agent.CreateSessionAsync();

// 跨多�?Run 保持上下�?await agent.RunAsync("Hello", session);
await agent.RunAsync("What did I just say?", session); // 代理会记得上下文

// 序列化与恢复
JsonElement saved = await agent.SerializeSessionAsync(session);
AgentSession restored = await agent.DeserializeSessionAsync(saved);
```

### 4.2 AgentRunOptions �?运行配置

```csharp
public class AgentRunOptions
{
    public ChatOptions? ChatOptions { get; set; }        // 聊天参数（Temperature等）
    public IList<AITool>? Tools { get; set; }            // 可用工具列表
    public ChatResponseFormat? ResponseFormat { get; set; } // 结构化输出格�?}
```

### 4.3 AgentResponse �?响应处理

```csharp
// 基本响应
AgentResponse response = await agent.RunAsync("Hello");
Console.WriteLine(response.Text);          // 文本内容
foreach (var content in response.Contents) // 内容列表（文本、函数调用等�?
// 结构化输�?AgentResponse<MyOutputType> typed = await agent.RunAsync<MyOutputType>("...");
MyOutputType result = typed.Result;        // 强类型结�?
// 流式响应
await foreach (AgentResponseUpdate update in agent.RunStreamingAsync("..."))
{
    Console.Write(update.Text);
}
```

### 4.4 AIContextProvider �?上下文注�?
AIContextProvider 是扩展代理能力的主要方式，通过两个钩子方法运行�?
```
┌────────────────────────────────────────────�?�? ProvideAIContextAsync() �?运行�?          �?�? �?注入 Instructions、Tools、Resources     �?├────────────────────────────────────────────�?�? RunCoreAsync() �?代理执行                  �?├────────────────────────────────────────────�?�? StoreAIContextAsync() �?运行�?            �?�? �?提取信息、更�?State                    �?└────────────────────────────────────────────�?```

```csharp
// 在构造代理时注册 Provider
var agent = chatClient.AsAIAgent(new ChatClientAgentOptions
{
    AIContextProviders = [myProvider]
});
```

### 4.5 AgentRunContext �?运行时上下文

通过静态属性在整个运行时上下文中传递：

```csharp
AIAgent.CurrentRunContext    // 当前运行的上下文
```

### 4.6 GetService �?服务获取

```csharp
// 从代理中获取特定服务
var chatClient = agent.GetService<IChatClient>();
var metadata = agent.GetService<AIAgentMetadata>();
```

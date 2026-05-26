# Microsoft Agent Framework - Memory 记忆系统�?Agent Skills 技能系�?
> 原始完整文档: [README.md](../README.md)
> 上一�? [11-observability-and-security.md](./11-observability-and-security.md)
> 下一�? [13-declarative-and-evaluation.md](./13-declarative-and-evaluation.md)

---

## 15. Memory 记忆系统

### 15.1 Memory 类型

| 类型 | 场景 | 实现方式 |
|------|------|---------|
| Session Memory | 会话内记�?| `AIContextProvider` + `ProviderSessionState` |
| Persistent Memory | 跨会话记�?| Session 序列�?反序列化 |
| User Memory | 用户级别记忆 | 数据�?+ `AIContextProvider` |
| Foundry Memory | Foundry 集成 | `FoundryMemoryProvider` |
| Mem0 Memory | Mem0 记忆 | `Mem0Provider` |

### 15.2 自定�?Memory Provider

核心模式三项�?
1. **ProvideAIContextAsync**: 运行前注入已知信�?2. **StoreAIContextAsync**: 运行后提取并保存新信�?3. **StateKeys**: 声明状态键

```csharp
public class UserMemoryProvider : AIContextProvider
{
    private readonly ProviderSessionState<UserProfile> _state;

    public override IReadOnlyList<string> StateKeys => [_state.StateKey];

    protected override async ValueTask<AIContext> ProvideAIContextAsync(
        InvokingContext context, CancellationToken ct)
    {
        var profile = _state.GetOrInitializeState(context.Session);
        return new AIContext
        {
            Instructions = $"User: {profile.Name}, {profile.Preferences}"
        };
    }

    protected override async ValueTask StoreAIContextAsync(
        InvokedContext context, CancellationToken ct)
    {
        // 从对话中提取新的用户信息并更�?State
    }
}
```

### 15.3 会话序列化与 Memory

Memory 状态会自动包含在会话序列化中：

```csharp
// 序列化会话（包含所�?Provider 状态）
JsonElement state = await agent.SerializeSessionAsync(session);

// 存储到数据库
await db.SaveAsync(sessionId, state);

// 后续恢复
JsonElement saved = await db.LoadAsync(sessionId);
AgentSession restored = await agent.DeserializeSessionAsync(saved);
```

### 15.4 Foundry Memory

```csharp
var memoryOptions = new FoundryMemoryProviderOptions
{
    MemoryStoreName = "my-memory-store"
};

var memory = new FoundryMemoryProvider(memoryOptions);
var agent = chatClient.AsAIAgent(new ChatClientAgentOptions
{
    AIContextProviders = [memory]
});
```

---

## 16. Agent Skills 技能系�?
### 16.1 Skills 类型

| 类型 | 说明 |
|------|------|
| File-based Skills | 基于文件系统的技能（脚本执行�?|
| Code-defined Skills | 通过 `AgentInlineSkill` 在代码中定义 |
| Class-based Skills | 继承 `AgentClassSkill` 的类 |
| Mixed Skills | 混合多种技能类�?|
| DI-backed Skills | 通过依赖注入注册的技�?|

### 16.2 File-based Skills

```csharp
var runner = new SubprocessScriptRunner();
var skills = AgentSkillsProvider.FromDirectory(
    "./skills",
    scriptRunner: runner);

// �?Skills 绑定到代�?AIAgent agent = chatClient.AsAIAgent(
    tools: skills.GetAsTools());
```

### 16.3 Code-defined Skills

```csharp
var skill = new AgentInlineSkill(
    name: "DataProcessor",
    description: "Processes CSV data",
    resources: new Dictionary<string, string>
    {
        ["script.py"] = File.ReadAllText("./scripts/process.py")
    });

var skills = new AgentSkillsProvider([skill]);
```

### 16.4 Class-based Skills

```csharp
public class DataAnalysisSkill : AgentClassSkill
{
    public DataAnalysisSkill() : base("DataAnalysis") { }

    [SkillFunction("Analyze data for trends")]
    public string Analyze([SkillParameter("The data to analyze")] string data)
    {
        // 实现分析逻辑
        return "Analysis result";
    }
}

var skills = new AgentSkillsProvider([new DataAnalysisSkill()]);
```

### 16.5 DI-backed Skills

```csharp
services.AddSingleton<SubprocessScriptRunner>();
services.AddSingleton<AgentSkillsProvider>(sp =>
    AgentSkillsProvider.FromDirectory("./skills", sp.GetRequiredService<SubprocessScriptRunner>()));
```

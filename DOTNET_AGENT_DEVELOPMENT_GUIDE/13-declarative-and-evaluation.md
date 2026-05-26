# Microsoft Agent Framework - 声明式代理与评估

> 原始完整文档: [README.md](../README.md)
> 上一�? [12-memory-and-skills.md](./12-memory-and-skills.md)
> 下一�? [14-packages-and-environment.md](./14-packages-and-environment.md)

---

## 17. 声明式代�?(Declarative Agents)

### 17.1 概述

声明式代理允许通过 YAML 配置定义代理，无需编写代理创建代码。适合快速原型和批量代理部署�?
### 17.2 YAML 定义

```yaml
# agent-bot.yaml
name: CustomerSupportBot
instructions: "You are a helpful customer support agent."
model: gpt-5.4-mini
tools:
  - fetch_knowledge_base
  - create_ticket
```

### 17.3 使用声明式代�?
```csharp
// �?YAML 加载
var factory = new PromptAgentFactory("agent-bot.yaml");
AIAgent agent = factory.CreateAgent();

// 或通过声明式聊天客户端
var chatClient = new DeclarativeChatClient("agent-bot.yaml");
```

---

## 18. 评估 (Evaluation)

### 18.1 概述

框架集成了评估能力，支持�?- **简单评�?*: 对代理响应进行人�?自动评分
- **预期输出评估**: 验证输出是否符合预期
- **多模态评�?*: 支持图像等多模态输入评�?- **自定义评�?*: 使用自定义评估逻辑

### 18.2 Foundry Evals 集成

```csharp
using Microsoft.Agents.AI.Foundry.Evaluation;

var evals = new FoundryEvals();

// 评估代理
var result = await evals.EvaluateAsync(agent, testCases);
Console.WriteLine($"Pass rate: {result.PassRate}");
```

### 18.3 代码示例

```csharp
var evaluator = new SimpleEvaluator();

var testCases = new List<TestCase>
{
    new("What is the capital of France?") { Expected = "Paris" },
    new("What is 2 + 2?") { Expected = "4" },
};

var results = await evaluator.EvaluateAsync(agent, testCases);
foreach (var r in results)
{
    Console.WriteLine($"Q: {r.Question}, Score: {r.Score}");
}
```

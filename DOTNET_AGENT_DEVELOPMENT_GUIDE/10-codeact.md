# Microsoft Agent Framework - CodeAct 代码执行

> 原始完整文档: [README.md](../README.md)
> 上一�? [09-protocols.md](./09-protocols.md)
> 下一�? [11-observability-and-security.md](./11-observability-and-security.md)

---

## 12. CodeAct 代码执行

### 12.1 概述

CodeAct 允许代理在安全的 Hyperlight 沙箱中执行代码。支持两种模式：
- **Interpreter 模式**: 仅代码执行，无外部工�?- **Tool-Enabled 模式**: 代码执行过程中可调用注入的工�?
### 12.2 Tool-Enabled 模式

```csharp
var fetchDocs = AIFunctionFactory.Create(FetchDocs, name: "fetch_docs");
var queryData = AIFunctionFactory.Create(QueryData, name: "query_data");

var codeact = new HyperlightCodeActProvider(new HyperlightCodeActProviderOptions
{
    Tools = [fetchDocs, queryData],
    WorkspaceRoot = "./workdir",
    AllowedDomains = [new AllowedDomain("api.github.com", ["GET"])],
});

// 直接工具（不�?CodeAct 中）
var sendEmail = AIFunctionFactory.Create(SendEmail, name: "send_email");

var agent = chatClient.AsAIAgent(
    instructions: "You are a helpful assistant.",
    options: new ChatClientAgentOptions
    {
        Tools = [sendEmail],  // Direct-only tool
        AIContextProviders = [codeact],
    });
```

### 12.3 Interpreter 模式

```csharp
var codeact = new HyperlightCodeActProvider(new HyperlightCodeActProviderOptions
{
    WorkspaceRoot = "./data",
});

var agent = chatClient.AsAIAgent(
    instructions: "You are a code interpreter.",
    options: new ChatClientAgentOptions
    {
        AIContextProviders = [codeact],
    });
```

### 12.4 手动静态连�?
```csharp
using var executeCode = new HyperlightExecuteCodeFunction(
    new HyperlightCodeActProviderOptions
    {
        Tools = [fetchDocs, queryData],
        WorkspaceRoot = "./workdir",
    });

var codeactInstructions = executeCode.BuildInstructions(toolsVisibleToModel: false);

var agent = chatClient.AsAIAgent(
    instructions: $"You are a helpful assistant.\n\n{codeactInstructions}",
    options: new ChatClientAgentOptions
    {
        Tools = [sendEmail, executeCode.AsAIFunction()],
    });
```

### 12.5 审批模式

```csharp
// 敏感工具触发代码执行审批
var sensitiveAction = new ApprovalRequiredAIFunction(
    AIFunctionFactory.Create(DeleteRecords, name: "delete_records"));

var codeact = new HyperlightCodeActProvider(new HyperlightCodeActProviderOptions
{
    Tools = [fetchDocs, sensitiveAction],  // sensitiveAction 触发审批
});
```

### 12.6 关键类型

| 类型 | 说明 |
|------|------|
| `HyperlightCodeActProvider` | `AIContextProvider` 实现，注�?`execute_code` 工具 |
| `HyperlightExecuteCodeFunction` | 独立的代码执�?AIFunction |
| `HyperlightCodeActProviderOptions` | 配置选项 |
| `CodeActApprovalMode` | 审批模式枚举 |
| `FileMount` | 文件挂载配置 |
| `AllowedDomain` | 网络允许�?|

### 12.7 NuGet �?
```
Microsoft.Agents.AI.Hyperlight  (可选包，net8.0+)
```

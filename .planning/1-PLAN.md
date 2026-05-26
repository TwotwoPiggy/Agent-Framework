# Phase 1 执行计划 (PLAN)

## 目标 (Objective)
构建 AgentBox SDK 的核心项目结构，实现自动读取 `appsettings.json` 的配置绑定，并完成对 OpenAI 兼容接口（如 DeepSeek/Qwen）、Anthropic 和 Gemini 的底层多模型适配工厂。最终提供 `AgentBox.Create()` 极简 API。

## 步骤拆解 (Steps)

### Step 1: 项目与解决方案初始化
1. 创建解决方案 `AgentBox.sln`。
2. 创建类库项目 `src/AgentBox.SDK/AgentBox.SDK.csproj`。
3. 配置 `<TargetFrameworks>net8.0;net10.0</TargetFrameworks>`。
4. 添加依赖包：
   - `Microsoft.Agents.AI`
   - `Microsoft.Agents.AI.Anthropic`
   - `Microsoft.Agents.AI.OpenAI`
   - `Google.GenAI`
   - `Azure.AI.OpenAI`
   - `Microsoft.Extensions.Configuration.Json`
   - `Microsoft.Extensions.Configuration.EnvironmentVariables`
   - `Microsoft.Extensions.Configuration.Binder`

### Step 2: 强类型配置系统开发 (Configuration)
1. 在 `src/AgentBox.SDK/Configuration/` 创建 `AgentBoxOptions.cs`。
2. 创建 `ProviderOptions.cs`。
3. 创建 `ConfigurationExtensions.cs`。

### Step 3: 多模型客户端工厂 (ProviderFactory)
1. 在 `src/AgentBox.SDK/Providers/` 创建 `ProviderFactory.cs`。
2. 实现 `CreateChatClient` 方法。
3. 实现 `OpenAICompatible`、`Anthropic` 和 `Gemini` 分支。

### Step 4: 极简静态入口与 Fluent Builder
1. 创建 `src/AgentBox.SDK/AgentBoxBuilder.cs`。
2. 创建 `src/AgentBox.SDK/AgentBox.cs`。

### Step 5: 测试程序 (验证环节)
1. 创建控制台测试项目 `samples/01-hello-deepseek`。
2. 编写测试。

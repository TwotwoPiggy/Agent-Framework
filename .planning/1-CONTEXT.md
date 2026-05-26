# Phase 1 实施上下文与决策 (CONTEXT)

**关联阶段**: Phase 1 - SDK 核心与配置解析

## 核心设计决策 (Implementation Decisions)

1. **目标框架 (Target Frameworks)**
   - **决策**: 采用多目标框架编译 `<TargetFrameworks>net8.0;net10.0</TargetFrameworks>`。
   - **理由**: 提供向下兼容性，使得仍停留在 .NET 8 长期支持版 (LTS) 的企业级项目也能接入 AgentBox 框架。

2. **自动配置加载机制 (Configuration Auto-loading)**
   - **决策**: `AgentBox.Create()` 与 `AgentBox.CreateBuilder()` 等静态入口需在**内部隐式构建 `IConfiguration` 实例**。
   - **具体行为**: 自动挂载当前运行目录的 `appsettings.json` 以及环境变量。
   - **理由**: 确保在非 ASP.NET Core / 无 Host 容器的简单控制台项目中，开发者只需一行代码即可读取配置并启动大模型连接，真正实现“开箱即用”。

3. **配置覆盖优先级 (Configuration Precedence)**
   - **决策**: **代码传参优先于配置文件**。
   - **具体行为**: `appsettings.json` 作为项目的全局底层基准设置。当开发者在调用 `AgentBox.Create` 或配置 Fluent API 时传入显式参数（例如替换一个临时测试的 Model 名称），传入参数将无缝覆盖配置文件中的对应项。
   - **理由**: 兼顾标准环境部署（全靠配置）和灵活本地开发调试（代码热重载、临时替换）。

## 待研发边界 (Scope Boundaries)
- 本阶段仅聚焦 SDK 基础类结构与配置绑定（AgentBoxOptions, ProviderFactory）。
- 提供控制台演示即可，项目模板脚手架（dotnet new）的打包与分发延后至 Phase 2。

# 需求规格说明 (REQUIREMENTS)

## 1. 业务需求
- **REQ-1.1**: 将原本的 Agent 开发指南文档改造为一个实际可用的高层封装 SDK (AgentBox)。
- **REQ-1.2**: 提供个人可以用来快速搭建和开发不同类型 Agent（控制台、工具、工作流等）的基础设施。
- **REQ-1.3**: 提供项目脚手架（项目模板），开发者可以直接通过命令行生成对应的工程结构。

## 2. 功能需求
- **REQ-2.1 [多模型支持]**: 必须支持通过 OpenAI 兼容协议接入国产大模型（DeepSeek, Qwen, GLM, MiniMax, Kimi, MiMo等），同时支持原生的 Anthropic 和 Gemini SDK。
- **REQ-2.2 [配置驱动]**: 支持从 `appsettings.json` 自动读取模型提供商、Endpoint 和 ApiKey。
- **REQ-2.3 [极简 API]**: 提供如 `AgentBox.Create("instructions")` 的一行代码创建 Agent 的能力。
- **REQ-2.4 [预置模板]**: 提供至少包括控制台代理（Console Agent）、工具代理（Tool Agent）和工作流代理（Workflow Agent）等项目模板。

## 3. 非功能需求
- **REQ-3.1 [架构解耦]**: AgentBox 必须通过 NuGet 包形式引用 Microsoft Agent Framework，不应将源码放入仓库中。
- **REQ-3.2 [开源准备]**: 目录结构应遵循标准的开源 C# 库结构（src, tests, samples, docs, templates）。
- **REQ-3.3 [易用性]**: 使用 SDK 必须大幅度减少原本实例化 `AIAgent` 时的样板代码。

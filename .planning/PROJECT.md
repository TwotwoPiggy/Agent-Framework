# AgentBox 框架项目上下文

## 愿景 (Vision)
将当前纯文档项目 (`dotnet-agent-development-guide`) 转型为一个**支持多模型的个人 AI Agent 快速开发工具箱 (AgentBox SDK)**。

## 定位 (Positioning)
- 面向个人的 Agent 开发脚手架，用于快速搭建基于大语言模型（特别是兼容 OpenAI 协议的国产大模型）的应用。
- 是 `Microsoft Agent Framework` 的高层封装层，提供极简的 API（如 `AgentBox.Create`）。
- 包含配套的 `dotnet new` 项目模板，实现开箱即用。

## 核心价值 (Core Values)
1. **多模型无缝切换**：通过统一的 OpenAI 兼容协议接入 DeepSeek、Qwen、GLM、MiniMax、Kimi 等，以及专有协议的 Anthropic 和 Gemini。
2. **配置驱动**：原生支持基于 `appsettings.json` 的模型及环境配置，无需在代码中硬编码秘钥和 Endpoint。
3. **极简体验**：将框架底层复杂的样板代码简化至 1-3 行代码。
4. **开源友好**：清晰的分层架构（SDK、模板、示例、文档），便于未来发布到开源社区。

## 项目结构规范 (Project Structure)
- `src/AgentBox.SDK/` - 核心 SDK
- `templates/` - 预置的 dotnet new 项目模板
- `samples/` - 演示不同功能的示例代码
- `docs/` - 框架配套的参考指南文档（即当前仓库现有 Markdown 的迁移）

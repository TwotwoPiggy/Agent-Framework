# 路线图 (ROADMAP)

## Phase 1: SDK 核心与配置解析
- [x] 初始化解决方案 `AgentBox.sln` 及其目录结构。
- [x] 创建 `AgentBox.SDK` 项目，并配置所需的 NuGet 依赖项（Microsoft.Agents.AI, Configuration 等）。
- [x] 实现 `AgentBoxOptions` 和强类型的 `appsettings.json` 自动绑定。
- [x] 实现 `ProviderFactory`，支持统一工厂模式生成不同模型的 `ChatClient`（OpenAICompatible, Anthropic, Gemini）。
- [x] 实现 `AgentFactory.Create` 静态工厂与 Fluent Builder，提供简化版的一键创建 API。

## Phase 2: 项目模板开发
- [ ] 构建 `AgentBox.Templates` 结构配置 (`.template.config/template.json`)。
- [ ] 编写基础的 `agentbox-console` 模板，内置 `appsettings.json` 并演示如何快速连接 LLM 启动对话。
- [ ] 编写带工具调用的 `agentbox-tool` 模板，展示函数调用的快捷注册方式。
- [ ] 编写工作流 `agentbox-workflow` 模板，展示多 Agent 协同。

## Phase 3: 示例与调试
- [ ] 在 `samples/` 下提供具体调用示例，如 `01-hello-deepseek`（纯代码配置及 `appsettings` 配置演示）。
- [ ] 编写对各核心逻辑组件（配置解析、工厂创建）的单元测试。
- [ ] 测试全部包的打包验证。

## Phase 4: 文档迁移与重构
- [ ] 移动原有的文档资源到 `docs/` 文件夹。
- [ ] 重写 `README.md`，提供针对框架的新版使用说明，重点突出模型接入能力和极简的 API 设计。

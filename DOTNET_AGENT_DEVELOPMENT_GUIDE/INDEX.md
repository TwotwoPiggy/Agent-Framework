# Microsoft Agent Framework - .NET 开发指南（拆分版）

> 此目录是 [README.md](../README.md) 的拆分版本，将内容按主题划分为多个子文档，以减少单次加载的上下文长度�?>
> **原始完整文档仍保留不�?*: [README.md](../README.md)

---

## 文档索引

| 编号 | 主题 | 文件 | 内容 | 行数 |
|------|------|------|------|------|
| 01 | 项目概述与核心架�?| [01-overview-and-architecture.md](./01-overview-and-architecture.md) | 项目介绍、核心特性、目录结构、架构层次、AIAgent 核心抽象�?| ~160 |
| 02 | 快速开�?| [02-quick-start.md](./02-quick-start.md) | Hello Agent、添加工具、多轮对话、Memory、Workflow、托�?| ~180 |
| 03 | 核心概念深入解析 | [03-core-concepts.md](./03-core-concepts.md) | Session、RunOptions、Response、ContextProvider、RunContext、GetService | ~90 |
| 04 | Agent Provider 后端提供�?| [04-providers.md](./04-providers.md) | Azure OpenAI、OpenAI、Anthropic、Gemini、Ollama、ONNX �?11 �?Provider | ~95 |
| 05 | Agent 构建与扩�?| [05-agent-building.md](./05-agent-building.md) | Builder、Middleware、结构化输出、Function Tools、审批、插件、对话压�?| ~170 |
| 06 | Workflow 工作流系�?| [06-workflows.md](./06-workflows.md) | 核心概念、Streaming、预构建模式、Executor、Loop、ConditionalEdges、Checkpoint | ~240 |
| 07 | Durable Agents 持久化代�?| [07-durable-agents.md](./07-durable-agents.md) | 概述、架构、Azure Functions/Console 托管、多代理编排、Streaming、TTL | ~120 |
| 08 | 托管与部�?| [08-hosting.md](./08-hosting.md) | HostedAgent、DevUI、M365 集成 | ~60 |
| 09 | A2A �?AGUI 通信协议 | [09-protocols.md](./09-protocols.md) | A2A Server/Client、AGUI Server/Client、事件类�?| ~105 |
| 10 | CodeAct 代码执行 | [10-codeact.md](./10-codeact.md) | Tool-Enabled/Interpreter 模式、手动连线、审批模式、关键类�?| ~100 |
| 11 | 可观测性与安全治理 | [11-observability-and-security.md](./11-observability-and-security.md) | OpenTelemetry、Aspire Dashboard、FIDES、Purview、安全提�?| ~95 |
| 12 | Memory �?Skills | [12-memory-and-skills.md](./12-memory-and-skills.md) | Memory 类型、自定义 Provider、序列化、Skills 类型（File/Code/Class/DI�?| ~145 |
| 13 | 声明式代理与评估 | [13-declarative-and-evaluation.md](./13-declarative-and-evaluation.md) | YAML 定义、Foundry Evals、简单评�?| ~70 |
| 14 | NuGet 包索引与环境配置 | [14-packages-and-environment.md](./14-packages-and-environment.md) | 完整包索引、环境变量、认证、DTS、Nightly Builds、SK 迁移 | ~125 |
| 15 | 附录 | [15-appendix.md](./15-appendix.md) | 官方资源、示例导航、常见惯用语 | ~50 |

---

## 使用建议

根据不同的开发任务，只需加载相关的子文档�?
| 场景 | 建议加载 |
|------|---------|
| **初次了解框架** | [01](./01-overview-and-architecture.md) �?[02](./02-quick-start.md) �?[03](./03-core-concepts.md) |
| **编写代理代码** | [03](./03-core-concepts.md) + [04](./04-providers.md) + [05](./05-agent-building.md) |
| **设计工作�?* | [06](./06-workflows.md) + [07](./07-durable-agents.md) |
| **部署代理** | [08](./08-hosting.md) + [09](./09-protocols.md) |
| **添加安全与监�?* | [11](./11-observability-and-security.md) |
| **实现记忆/技�?* | [12](./12-memory-and-skills.md) |
| **查阅包和配置** | [14](./14-packages-and-environment.md) |
| **需要完整参�?* | 直接使用 [README.md](../README.md) |

# Microsoft Agent Framework 学习示例

基于 [Microsoft Agent Framework](https://learn.microsoft.com/en-us/agent-framework/overview/agent-framework-overview) 的 .NET 示例项目，支持 **DeepSeek** 和 **OpenAI**。

## 环境要求

- .NET 8.0 SDK
- DeepSeek API Key 或 OpenAI API Key

## API Key 配置

各项目的 `Program.cs` 开头有两行配置，直接修改即可：

```csharp
var apiKey = "your-api-key-here";  // 填入 DeepSeek 或 OpenAI 的 API Key
var useDeepSeek = true;            // true=DeepSeek, false=OpenAI
```

- DeepSeek Key 获取：[platform.deepseek.com](https://platform.deepseek.com)
- OpenAI Key 获取：[platform.openai.com](https://platform.openai.com)

> 注意：勿将真实 Key 提交到 Git。

## 项目说明

| 项目 | 说明 | 运行 |
|------|------|------|
| **AgentFrameworkQuickStart** | 最简 Agent，对话式交互 | `cd src/AgentFrameworkQuickStart/AgentFrameworkQuickStart && dotnet run` |
| **AgentWithTools** | 带 Function Calling 的 Agent（天气、计算器） | `cd src/AgentWithTools/AgentWithTools && dotnet run` |
| **MultiAgentWorkflow** | 多 Agent 并发 Workflow（物理学家+化学家） | `cd src/MultiAgentWorkflow/MultiAgentWorkflow && dotnet run` |

## 快速开始

```powershell
# 1. 打开 Program.cs，填入 apiKey，设置 useDeepSeek
# 2. 运行
cd src\AgentFrameworkQuickStart\AgentFrameworkQuickStart
dotnet run
```

## 学习路径

1. **阶段 1**：`AgentFrameworkQuickStart` - 理解 Agent 基础用法
2. **阶段 2**：`AgentWithTools` - 学习 Function Tools 集成
3. **阶段 3**：`MultiAgentWorkflow` - 掌握 Workflow 与多 Agent 编排

详见 [docs/学习笔记.md](docs/学习笔记.md)。

## 参考

- [Agent Framework 官方文档](https://learn.microsoft.com/en-us/agent-framework/)
- [GitHub 仓库](https://github.com/microsoft/agent-framework)

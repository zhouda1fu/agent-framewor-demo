// Agent Framework - 多 Agent 并行 Workflow 示例
// 同一问题同时发送给两个专家 Agent（物理学家、化学家），汇总答案

using System.ClientModel;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;
using ChatMessage = Microsoft.Extensions.AI.ChatMessage;

// 配置 API
var apiKey = "your-api-key-here";  // 直接填入 DeepSeek 或 OpenAI 的 API Key
var useDeepSeek = true;            // true=DeepSeek, false=OpenAI

var (model, endpoint) = useDeepSeek
    ? ("deepseek-chat", new Uri("https://api.deepseek.com"))
    : ("gpt-4o-mini", (Uri?)null);

var chatClient = endpoint is not null
    ? new ChatClient(model, new ApiKeyCredential(apiKey), new OpenAIClientOptions { Endpoint = endpoint })
    : new ChatClient(model, apiKey);

// 转换为 IChatClient（Workflow 的 Agent 需要）
var ichatClient = chatClient.AsIChatClient();

// 创建两个专家 Agent
var physicist = new ChatClientAgent(
    ichatClient,
    name: "Physicist",
    instructions: "你是物理学专家。请从物理学角度简洁回答问题，用中文。");

var chemist = new ChatClientAgent(
    ichatClient,
    name: "Chemist",
    instructions: "你是化学专家。请从化学角度简洁回答问题，用中文。");

// 构建并发 Workflow：两个 Agent 并行处理，汇总结果
var workflow = AgentWorkflowBuilder.BuildConcurrent(
    workflowName: "ExpertConcurrent",
    agents: [physicist, chemist],
    aggregator: (results) =>
    {
        var combined = new List<ChatMessage>();
        foreach (var list in results)
            combined.AddRange(list);
        return combined;
    });

Console.WriteLine($"使用模型: {model}");
Console.WriteLine("Workflow: 物理学家 + 化学家 并行回答，汇总输出");
Console.WriteLine("输入问题，输入 'exit' 退出。");
Console.WriteLine();

while (true)
{
    Console.Write("问题: ");
    var question = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(question) || question.Equals("exit", StringComparison.OrdinalIgnoreCase))
        break;

    try
    {
        await using var run = await InProcessExecution.Default.StreamAsync(workflow, question);

        await foreach (var evt in run.WatchStreamAsync())
        {
            if (evt is WorkflowOutputEvent outputEvent && outputEvent.Data is List<ChatMessage> messages)
            {
                Console.WriteLine("\n--- 汇总回答 ---");
                foreach (var msg in messages.Where(m => !string.IsNullOrEmpty(m.Text)))
                    Console.WriteLine($"[{msg.AuthorName}]: {msg.Text}");
                Console.WriteLine();
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"错误: {ex.Message}");
    }
}

return 0;

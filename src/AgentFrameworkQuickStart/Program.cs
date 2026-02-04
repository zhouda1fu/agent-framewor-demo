// Microsoft Agent Framework 快速入门 - 使用 DeepSeek (OpenAI 兼容 API)

using System.ClientModel;
using Microsoft.Agents.AI;
using OpenAI;
using OpenAI.Chat;

var apiKey = "your-api-key-here";  // 直接填入 DeepSeek 或 OpenAI 的 API Key
var useDeepSeek = true;            // true=DeepSeek, false=OpenAI

var (model, endpoint) = useDeepSeek
    ? ("deepseek-chat", new Uri("https://api.deepseek.com"))
    : ("gpt-4o-mini", (Uri?)null);

// 创建 ChatClient（DeepSeek 使用 OpenAI 兼容 API）
var clientOptions = endpoint is not null
    ? new OpenAIClientOptions { Endpoint = endpoint }
    : null;

var chatClient = clientOptions is not null
    ? new ChatClient(model, new ApiKeyCredential(apiKey), clientOptions)
    : new ChatClient(model, apiKey);

// 创建 Agent
var agent = chatClient.AsAIAgent(
    name: "Assistant",
    instructions: "你是一个有帮助的助手，善于讲笑话。请用中文回答。");

Console.WriteLine($"使用模型: {model} ({ (useDeepSeek ? "DeepSeek" : "OpenAI") })");
Console.WriteLine("输入消息与 Agent 对话，输入 'exit' 退出。");
Console.WriteLine();

while (true)
{
    Console.Write("你: ");
    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input) || input.Equals("exit", StringComparison.OrdinalIgnoreCase))
        break;

    try
    {
        var response = await agent.RunAsync(input);
        Console.WriteLine($"助手: {response}");
        Console.WriteLine();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"错误: {ex.Message}");
    }
}

return 0;

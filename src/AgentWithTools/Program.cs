// Agent Framework - 带 Function Tools 的 Agent 示例

using System.ClientModel;
using System.ComponentModel;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;

// 配置 API
var apiKey = "your-api-key-here";   // 直接填入 DeepSeek 或 OpenAI 的 API Key
var useDeepSeek = true;            // true=DeepSeek, false=OpenAI

// 工具函数：获取天气
static string GetWeather(
    [Description("城市名称，如北京、上海")] string location,
    [Description("温度单位：celsius 或 fahrenheit")] string unit = "celsius")
{
    var temp = unit == "fahrenheit" ? "59" : "15";
    return $"【天气工具】{location} 当前天气：多云，温度 {temp}°{unit[0]}";
}

// 工具函数：计算器
static string Calculator(
    [Description("数学表达式，如 2+3*4")] string expression)
{
    try
    {
        var result = new System.Data.DataTable().Compute(expression, null);
        return $"【计算器】{expression} = {result}";
    }
    catch
    {
        return $"【计算器】无法计算表达式: {expression}";
    }
}

// 创建 Tools
var tools = new List<AITool>
{
    AIFunctionFactory.Create(GetWeather),
    AIFunctionFactory.Create(Calculator),
};

var (model, endpoint) = useDeepSeek
    ? ("deepseek-chat", new Uri("https://api.deepseek.com"))
    : ("gpt-4o-mini", (Uri?)null);

var chatClient = endpoint is not null
    ? new ChatClient(model, new ApiKeyCredential(apiKey), new OpenAIClientOptions { Endpoint = endpoint })
    : new ChatClient(model, apiKey);

// 创建带工具的 Agent
var agent = chatClient.AsAIAgent(
    name: "ToolAgent",
    instructions: "你是一个有帮助的助手。你可以调用 get_weather 查询天气、调用 calculator 做数学计算。请用中文回答。",
    tools: tools);

Console.WriteLine($"使用模型: {model}");
Console.WriteLine("可用工具: GetWeather, Calculator");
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

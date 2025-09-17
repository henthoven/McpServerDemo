using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using ModelContextProtocol.SemanticKernel.Extensions;

Console.WriteLine("Press enter to start");
Console.ReadLine();

// credentials
var deploymentName = "gpt-4.1";
var endpoint = "<MODEL URL>";
var apiKey = "<API KEY>";

// create the kernel
var builder = Kernel.CreateBuilder().AddAzureOpenAIChatCompletion(deploymentName, endpoint, apiKey);

// build the kernel
Kernel kernel = builder.Build();
await kernel.Plugins.AddMcpFunctionsFromStdioServerAsync("McpServerDemo", "..\\..\\..\\..\\..\\McpServerDemo\\McpServerDemo\\bin\\Debug\\net9.0\\McpServerDemo.exe");

// Set parameters so that plugin methods are automatically called
OpenAIPromptExecutionSettings openAIPromptExecutionSettings = new()
{
    FunctionChoiceBehavior = FunctionChoiceBehavior.Auto(),
};

var chatCompletionService = kernel.GetRequiredService<IChatCompletionService>();
var history = new ChatHistory();
string? userInput;
do
{
    Console.Write("User > ");
    userInput = Console.ReadLine();
    if (!string.IsNullOrEmpty(userInput))
    {
        // Add input to the history
        history.AddUserMessage(userInput!);
        var result = await chatCompletionService.GetChatMessageContentAsync(
            history,
            executionSettings: openAIPromptExecutionSettings,
            kernel: kernel);
        Console.WriteLine("Assistant > " + result);

        // Add answer to the history
        history.AddMessage(result.Role, result.Content ?? string.Empty);
    }
} while (!String.IsNullOrEmpty(userInput));
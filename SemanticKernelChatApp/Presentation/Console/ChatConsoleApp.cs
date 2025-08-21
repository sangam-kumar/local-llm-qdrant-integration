using SemanticKernelChatApp.Core.UseCases;

namespace SemanticKernelChatApp.Presentation.Console;

public class ChatConsoleApp
{
    private readonly ChatUseCase _chatUseCase;

    public ChatConsoleApp(ChatUseCase chatUseCase)
    {
        _chatUseCase = chatUseCase;
    }

    public async Task RunAsync()
    {
        System.Console.WriteLine("=== Semantic Kernel Chat Application with Function Calling ===");
        System.Console.WriteLine("Type 'exit' to quit, 'clear' to clear history, 'history' to view conversation history");
        System.Console.WriteLine();
        System.Console.WriteLine("Try these function calling examples:");
        System.Console.WriteLine("📅 Time Functions:");
        System.Console.WriteLine("  - What time is it?");
        System.Console.WriteLine("⏰ Alarm Functions:");
        System.Console.WriteLine("  - Set alarm for 8");
        System.Console.WriteLine("  - What is the current alarm set?");
        System.Console.WriteLine("  - Change the alarm to 6:30 AM");
        System.Console.WriteLine("💡 Light Functions:");
        System.Console.WriteLine("  - Is the light on?");
        System.Console.WriteLine("  - Turn the light off please");
        System.Console.WriteLine("  - Turn on the light");
        System.Console.WriteLine("📄 Document Functions:");
        System.Console.WriteLine("  - Process this document: [file path]");
        System.Console.WriteLine("  - Search for information about [topic]");
        System.Console.WriteLine();

        while (true)
        {
            System.Console.Write("You: ");
            var input = System.Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(input))
                continue;

            if (input.ToLower() == "exit")
                break;

            if (input.ToLower() == "clear")
            {
                _chatUseCase.ClearConversationHistory();
                System.Console.WriteLine("Conversation history cleared.");
                continue;
            }

            if (input.ToLower() == "history")
            {
                DisplayConversationHistory();
                continue;
            }

            // Process the message
            System.Console.Write("AI: ");
            var response = await _chatUseCase.ProcessUserMessageAsync(input);
            System.Console.WriteLine(response);
            System.Console.WriteLine();
        }

        System.Console.WriteLine("Goodbye!");
    }

    private void DisplayConversationHistory()
    {
        var history = _chatUseCase.GetConversationHistory();
        
        if (!history.Any())
        {
            System.Console.WriteLine("No conversation history available.");
            return;
        }

        System.Console.WriteLine("\n=== Conversation History ===");
        foreach (var message in history)
        {
            var role = message.Role == "user" ? "You" : "AI";
            System.Console.WriteLine($"{role}: {message.Content}");
        }
        System.Console.WriteLine("=== End History ===\n");
    }
} 
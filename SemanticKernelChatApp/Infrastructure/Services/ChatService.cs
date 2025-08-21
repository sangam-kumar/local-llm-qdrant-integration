using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

using Microsoft.SemanticKernel.Connectors.Ollama;
using SemanticKernelChatApp.Core.Entities;
using SemanticKernelChatApp.Core.Interfaces;
using SemanticKernelChatApp.Infrastructure.Configuration;
using SemanticKernelChatApp.Infrastructure.Plugins;

namespace SemanticKernelChatApp.Infrastructure.Services;

public class ChatService : IChatService
{
    private readonly AppSettings _appSettings;
    private readonly ILogger<ChatService> _logger;
    private Kernel _kernel;
    private readonly List<ChatMessage> _conversationHistory;
    private readonly int _maxHistoryLength;

    public ChatService(
        Kernel kernel,
        AppSettings appSettings,
        ILogger<ChatService> logger)
    {
        _kernel = kernel;
        _appSettings = appSettings;
        _logger = logger;
        _conversationHistory = new List<ChatMessage>();
        _maxHistoryLength = _appSettings.Chat.MaxConversationHistory;
    }

    public async Task<string> SendMessageAsync(string message)
    {
        return await SendMessageAsync(message, _conversationHistory);
    }

    public async Task<string> SendMessageAsync(string message, List<ChatMessage> conversationHistory)
    {
        try
        {
            //_kernel = GetKernel();

            // Get the chat completion service
            var chatCompletionService = _kernel.GetRequiredService<IChatCompletionService>();
            System.Console.WriteLine("Chat completion service: " + chatCompletionService.GetType().Name);
            // Create a ChatHistory object
            var chatHistory = new ChatHistory();

            // Add system message with strong function calling instructions
            var systemPrompt = _appSettings.Chat.SystemPrompt +
                "\n\nYou are an AI assistant with access to smart home and document processing functions. " +
                "CRITICAL INSTRUCTIONS:\n" +
                "1. ALWAYS automatically call the appropriate function when users ask for something you can do\n" +
                "2. NEVER ask users to manually call functions - do it automatically\n" +
                "3. NEVER just return function names - always execute them and provide natural responses\n" +
                "4. When users ask about light status, time, alarms, or documents - immediately use the relevant function\n" +
                "5. Present function results in natural, conversational language\n\n" +
                "Available functions:\n" +
                "- Time: GetCurrentTime()\n" +
                "- Light: IsLightOn(), TurnOn(), TurnOff(), GetLightStatus()\n" +
                "- Alarm: SetAlarm(time), GetCurrentAlarm()\n" +
                "- Documents: ProcessWordDocumentAsync(filePath), SearchVectorStore(query)\n\n" +
                "EXAMPLES of correct behavior:\n" +
                "User: 'What time is it?' → Call GetCurrentTime() → Reply: 'The current time is [result]'\n" +
                "User: 'Is the light on?' → Call IsLightOn() → Reply: 'The light is currently [on/off]'\n" +
                "User: 'Turn off the light' → Call TurnOff() → Reply: 'I've turned off the light'\n" +
                "User: 'Process document.docx' → Call ProcessWordDocumentAsync() → Reply with processing results\n" +
                "User: 'Search for information about OEM' → Call SearchVectorStore('OEM') → Reply with search results\n";

            chatHistory.AddSystemMessage(systemPrompt);

            // Add conversation history
            foreach (var msg in conversationHistory.TakeLast(_maxHistoryLength))
            {
                if (msg.Role == "user")
                    chatHistory.AddUserMessage(msg.Content);
                else
                    chatHistory.AddAssistantMessage(msg.Content);
            }

            // Add current user message
            chatHistory.AddUserMessage(message);

            // Configure execution settings with function calling
            var executionSettings = new OllamaPromptExecutionSettings
            {
                FunctionChoiceBehavior = FunctionChoiceBehavior.Auto(),

                Temperature = 0.7f  // Lower temperature for more consistent function calling
            };

            // Get response with automatic function calling
            _logger.LogInformation("Sending message to Ollama with function calling enabled");
            var response = await chatCompletionService.GetChatMessageContentAsync(
                chatHistory,
                executionSettings,
                _kernel);
            // FunctteionResult result = null;
            // if (message.Contains("document"))
            // {
            //     result = await _kernel.InvokeAsync(
            //         "DocumentEmbedding", "ProcessWordDocument",
            //         new KernelArguments { ["filePath"] = "/home/vedanshVM/llm-poc/SKV2/Third_Party_Maintenance_TPM_Hardware.docx" }
            //     );
            // }
            // else
            // {
            //     result = await _kernel.InvokeAsync(
            //         "VectorSearch", "SearchVectorStore",
            //         new KernelArguments { ["query"] = "OEM" }
            //     );
            // }
            var responseText = response.Content ?? "I apologize, but I couldn't generate a response.";

            // Log function calls if any were made
            if (response.Metadata?.ContainsKey("FunctionCalls") == true)
            {
                _logger.LogInformation("Function calls were executed during this response");
            }
            // Add messages to conversation history
            var userMessage = new ChatMessage("user", message);
            var assistantMessage = new ChatMessage("assistant", responseText);

            conversationHistory.Add(userMessage);
            conversationHistory.Add(assistantMessage);

            // Update the main conversation history
            _conversationHistory.Clear();
            _conversationHistory.AddRange(conversationHistory.TakeLast(_maxHistoryLength * 2));

            _logger.LogInformation("Chat message processed successfully");
            return responseText;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing chat message");
            return $"I'm sorry, I encountered an error: {ex.Message}";
        }
    }

    public List<ChatMessage> GetConversationHistory()
    {
        return new List<ChatMessage>(_conversationHistory);
    }

    public void ClearConversationHistory()
    {
        _conversationHistory.Clear();
        _logger.LogInformation("Conversation history cleared");
    }
    
    public Kernel GetKernel()
    {
        var builder = Kernel.CreateBuilder();
        var modelId = "llama3.2";
        var endpoint = new Uri("http://localhost:11434");
        
        builder.Services.AddOllamaChatCompletion(modelId, endpoint);
        builder.Plugins.AddFromType<TimePlugin>();

        var kernel = builder.Build();
        return kernel;
    }
} 
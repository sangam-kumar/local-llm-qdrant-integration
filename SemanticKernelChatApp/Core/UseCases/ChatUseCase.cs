using SemanticKernelChatApp.Core.Entities;
using SemanticKernelChatApp.Core.Interfaces;

namespace SemanticKernelChatApp.Core.UseCases;

public class ChatUseCase
{
    private readonly IChatService _chatService;

    public ChatUseCase(IChatService chatService)
    {
        _chatService = chatService;
    }

    public async Task<string> ProcessUserMessageAsync(string message)
    {
        // Validate input
        if (string.IsNullOrWhiteSpace(message))
        {
            return "Please provide a valid message.";
        }

        // Process the message through the chat service
        return await _chatService.SendMessageAsync(message);
    }

    public List<ChatMessage> GetConversationHistory()
    {
        return _chatService.GetConversationHistory();
    }

    public void ClearConversationHistory()
    {
        _chatService.ClearConversationHistory();
    }
} 
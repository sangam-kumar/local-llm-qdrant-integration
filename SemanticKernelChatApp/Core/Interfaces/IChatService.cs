using SemanticKernelChatApp.Core.Entities;

namespace SemanticKernelChatApp.Core.Interfaces;

public interface IChatService
{
    Task<string> SendMessageAsync(string message);
    Task<string> SendMessageAsync(string message, List<ChatMessage> conversationHistory);
    List<ChatMessage> GetConversationHistory();
    void ClearConversationHistory();
} 
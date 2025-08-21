namespace SemanticKernelChatApp.Core.Entities;

public class ChatMessage
{
    public string Role { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public ChatMessage(string role, string content)
    {
        Role = role;
        Content = content;
    }

    public ChatMessage()
    {
    }
} 
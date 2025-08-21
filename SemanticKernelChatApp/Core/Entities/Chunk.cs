namespace SemanticKernelChatApp.Core.Entities;

public class Chunk
{
    public int Index { get; set; }
    public string Text { get; set; } = string.Empty;
    public int StartPosition { get; set; }
    public int EndPosition { get; set; }
    public string DocumentId { get; set; } = string.Empty;
} 
namespace SemanticKernelChatApp.Infrastructure.Configuration;

public class AppSettings
{
    public ChatSettings Chat { get; set; } = new();
    public EmbeddingSettings Embeddings { get; set; } = new();
    public OllamaSettings Ollama { get; set; } = new();
    public QdrantSettings Qdrant { get; set; } = new();
}

public class ChatSettings
{
    public string SystemPrompt { get; set; } = "You are a helpful AI assistant. Provide clear, concise, and accurate responses to user questions.";
    public int MaxConversationHistory { get; set; } = 10;
}

public class EmbeddingSettings
{
    public string CollectionName { get; set; } = "documents";
    public int ChunkSize { get; set; } = 1000;
    public int ChunkOverlap { get; set; } = 200;
    public int MaxResults { get; set; } = 5;
    public double SimilarityThreshold { get; set; } = 0.7;
}

public class OllamaSettings
{
    public string Endpoint { get; set; } = "http://localhost:11434";
    public string ModelName { get; set; } = "llama3";
}

public class QdrantSettings
{
    public string Host { get; set; } = "localhost";
            public int Port { get; set; } = 6334;
    public string CollectionName { get; set; } = "documents";
            public int VectorSize { get; set; } = 3072; // For llama3.2 embeddings
} 
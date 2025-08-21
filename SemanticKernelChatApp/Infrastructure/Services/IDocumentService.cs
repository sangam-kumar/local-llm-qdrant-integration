using SemanticKernelChatApp.Core.Entities;

namespace SemanticKernelChatApp.Infrastructure.Services;

public interface IDocumentService
{
    Task<string> ExtractTextFromWordDocumentAsync(string filePath);
    Task<List<string>> ChunkTextAsync(string text, int chunkSize, int overlap);
    Task<bool> FileExistsAsync(string filePath);
    Task<string> GetFileExtensionAsync(string filePath);
    
    // NEW METHOD: AI-Powered Smart Chunking
    Task<List<Chunk>> CreateSmartChunksAsync(Document document, int maxChunkSize = 1000);
    
    // NEW METHODS: Embedding Generation
    Task<float[]> GenerateEmbeddingAsync(string text, string modelName = "llama3.2");
    Task<float[]> GenerateEmbeddingDirectAsync(string text, string modelName = "llama3.2");
} 
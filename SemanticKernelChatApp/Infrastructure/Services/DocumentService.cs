using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Text;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.Ollama;

using SemanticKernelChatApp.Core.Entities;
using SemanticKernelChatApp.Infrastructure.Configuration;
using System.Text.Json;
using CoreDocument = SemanticKernelChatApp.Core.Entities.Document; // Alias to avoid conflict

namespace SemanticKernelChatApp.Infrastructure.Services;

public class DocumentService : IDocumentService
{
    private readonly ILogger<DocumentService> _logger;
    private readonly IChatCompletionService _chatCompletionService;

    private readonly AppSettings _appSettings;

    public DocumentService(
        ILogger<DocumentService> logger,
        IChatCompletionService chatCompletionService,
        AppSettings appSettings)
    {
        _logger = logger;
        _chatCompletionService = chatCompletionService;

        _appSettings = appSettings;
    }

    public async Task<string> ExtractTextFromWordDocumentAsync(string filePath)
    {
        try
        {
            using var document = WordprocessingDocument.Open(filePath, false);
            var body = document.MainDocumentPart?.Document.Body;
            
            if (body == null)
                return string.Empty;

            var textBuilder = new StringBuilder();
            
            foreach (var element in body.Elements())
            {
                if (element is Paragraph paragraph)
                {
                    var paragraphText = paragraph.InnerText;
                    if (!string.IsNullOrWhiteSpace(paragraphText))
                    {
                        textBuilder.AppendLine(paragraphText);
                    }
                }
            }

            return textBuilder.ToString().Trim();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to extract text from Word document: {ex.Message}", ex);
        }
    }

    public Task<List<string>> ChunkTextAsync(string text, int chunkSize, int overlap)
    {
        var chunks = new List<string>();
        var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        
        if (words.Length <= chunkSize)
        {
            chunks.Add(text);
            return Task.FromResult(chunks);
        }

        for (int i = 0; i < words.Length; i += chunkSize - overlap)
        {
            var chunkWords = words.Skip(i).Take(chunkSize).ToArray();
            var chunk = string.Join(" ", chunkWords);
            
            if (!string.IsNullOrWhiteSpace(chunk))
            {
                chunks.Add(chunk);
            }

            // Stop if we've reached the end
            if (i + chunkSize >= words.Length)
                break;
        }

        return Task.FromResult(chunks);
    }

    public Task<bool> FileExistsAsync(string filePath)
    {
        return Task.FromResult(File.Exists(filePath));
    }

    public Task<string> GetFileExtensionAsync(string filePath)
    {
        return Task.FromResult(Path.GetExtension(filePath).ToLowerInvariant());
    }

    // NEW AI-POWERED CHUNKING METHODS - ADDED BELOW EXISTING CODE
    public async Task<List<Chunk>> CreateSmartChunksAsync(CoreDocument document, int maxChunkSize = 1000)
    {
        try
        {
            _logger.LogInformation($"Creating AI-powered chunks for document: {document.FileName}");

            var sentences = document.Content.Split(new[] { '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);
            var chunks = new List<Chunk>();
            var currentChunk = new StringBuilder();
            var chunkIndex = 0;
            var startPosition = 0;

            foreach (var sentence in sentences)
            {
                var trimmedSentence = sentence.Trim();
                if (string.IsNullOrEmpty(trimmedSentence)) continue;

                // Use AI to determine if this sentence should start a new chunk
                var shouldStartNewChunk = await ShouldStartNewChunkAsync(currentChunk.ToString(), trimmedSentence);

                if (shouldStartNewChunk && currentChunk.Length > 0)
                {
                    chunks.Add(CreateChunk(document, currentChunk.ToString().Trim(), chunkIndex, startPosition));
                    chunkIndex++;
                    startPosition = document.Content.IndexOf(trimmedSentence, startPosition);
                    currentChunk.Clear();
                }

                currentChunk.Append(trimmedSentence).Append(". ");
            }

            if (currentChunk.Length > 0)
            {
                chunks.Add(CreateChunk(document, currentChunk.ToString().Trim(), chunkIndex, startPosition));
            }

            _logger.LogInformation($"Created {chunks.Count} AI-powered chunks for document: {document.FileName}");
            return chunks;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Failed to create AI chunks: {ex.Message}");
            // Fallback to existing simple chunking
            var fallbackChunks = await ChunkTextAsync(document.Content, maxChunkSize, 200);
            return fallbackChunks.Select((text, index) => new Chunk
            {
                Index = index,
                Text = text,
                StartPosition = 0,
                EndPosition = text.Length,
                DocumentId = document.Id
            }).ToList();
        }
    }

    private async Task<bool> ShouldStartNewChunkAsync(string currentChunk, string newSentence)
    {
        try
        {
            var prompt = $@"You are an AI assistant that determines if a new sentence should start a new chunk for document processing.

Current chunk: ""{currentChunk}""
New sentence: ""{newSentence}""

Should the new sentence start a new chunk? Consider:
1. Topic continuity
2. Logical flow
3. Semantic coherence

Respond with only 'YES' or 'NO'.";

            // Use phi2 via Semantic Kernel for chunking decisions
            var phi2Settings = new OllamaPromptExecutionSettings
            {
                ModelId = "llama3.2", // Specify phi2 for chunking
                Temperature = 0.1f  // Low temperature for consistent chunking decisions
            };

            var response = await _chatCompletionService.GetChatMessageContentAsync(
                prompt, 
                phi2Settings);
                
            var answer = response.Content?.Trim().ToUpper() ?? "NO";
            return answer.Contains("YES");
        }
        catch
        {
            // Fallback to simple chunking if AI fails
            return currentChunk.Length > 800;
        }
    }

    private Chunk CreateChunk(CoreDocument document, string text, int index, int startPosition)
    {
        return new Chunk
        {
            Index = index,
            Text = text,
            StartPosition = startPosition,
            EndPosition = startPosition + text.Length,
            DocumentId = document.Id
        };
    }

    // NEW EMBEDDING METHOD - ADDED BELOW EXISTING CODE
    public async Task<float[]> GenerateEmbeddingAsync(string text, string modelName = "llama3.2")
    {
        try
        {
            _logger.LogInformation($"Generating embedding using model: {modelName}");

            // Use Semantic Kernel embedding generator instead of direct HTTP calls
            // Use direct Ollama API instead of embedding generator
            var embedding = await GenerateEmbeddingDirectAsync(text, modelName);
            
            _logger.LogInformation($"Generated embedding with {embedding.Length} dimensions");
            return embedding;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Failed to generate embedding: {ex.Message}");
            throw new InvalidOperationException($"Embedding generation failed: {ex.Message}", ex);
        }
    }

    // Alternative method using direct Ollama API if needed
    public async Task<float[]> GenerateEmbeddingDirectAsync(string text, string modelName = "llama3.2")
    {
        try
        {
            _logger.LogInformation($"Generating embedding using direct Ollama API with model: {modelName}");

            var request = new
            {
                model = modelName,
                prompt = text
            };

            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Use configured Ollama endpoint from settings
            var ollamaUrl = _appSettings.Ollama.Endpoint;
            using var httpClient = new HttpClient();
            var response = await httpClient.PostAsync($"{ollamaUrl}/api/embeddings", content);
            response.EnsureSuccessStatusCode();

            var result = await JsonSerializer.DeserializeAsync<EmbeddingResponse>(
                await response.Content.ReadAsStreamAsync()
            );

            var embedding = result?.embedding ?? Array.Empty<float>();
            _logger.LogInformation($"Generated embedding with {embedding.Length} dimensions");

            return embedding;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Failed to generate embedding: {ex.Message}");
            throw new InvalidOperationException($"Embedding generation failed: {ex.Message}", ex);
        }
    }
} 